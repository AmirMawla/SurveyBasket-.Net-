using Azure.Core;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using SurveyBasket.BLL.Abstractions;
using SurveyBasket.BLL.Dtos.AnswerDtos;
using SurveyBasket.BLL.Dtos.QuestionDtoes;
using SurveyBasket.BLL.Errors;
using SurveyBasket.BLL.Interfaces;
using SurveyBasket.DAL.Data;
using SurveyBasket.DAL.Models;
using SurveyBasket.PL.Dtos.PollDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Claims;

namespace SurveyBasket.BLL.Repositories;

public class QuestionRepository : BaseRepository<Question> , IQuestionRepository
{
    private readonly AppDbContext _context;
    private readonly HybridCache _hybridCache;

    public QuestionRepository(AppDbContext context , HybridCache hybridCache) : base(context)
    {
        _context = context;
        _hybridCache = hybridCache;
    }




    public async Task<Result<IEnumerable<QuestionResponse>>> GetAllQuestionsAsync(int PollId, CancellationToken cancellationToken = default)
    {

        var PollExist = await _context.Polls.AnyAsync(q => q.Id == PollId);

        if (!PollExist)
            return Result.Failure<IEnumerable<QuestionResponse>>(PollErrors.PollNotFound);

        //var QuestionExists = await _context.Questions.AnyAsync(q => q.PollId == PollId);

        //if (!QuestionExists)
        //     return Result.Failure<IEnumerable<QuestionResponse>>(QuestionErrors.QuestionNotFound);

        var questions = await _context.Questions
            .Where(q => q.PollId == PollId)
            .Select(q => new QuestionResponse
            (
              q.Id,
              q.Content,
              q.Answers.Select(a => new AnswerResponse
                (
                  a.Id,
                  a.Content
                ))
            )).AsNoTracking().ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<QuestionResponse>>(questions);
    }



    public async Task<Result<IEnumerable<QuestionResponse>>> GetAvailableQuestionsAsync(int PollId, string UserId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(UserId))
            return Result.Failure<IEnumerable<QuestionResponse>>(UserErrors.UnauthorizedAccess);

        var VoteExist = await _context.Votes.AnyAsync(v => v.PollId == PollId && v.UserId == UserId, cancellationToken);
        if (VoteExist)
            return Result.Failure<IEnumerable<QuestionResponse>>(VoteErrors.VoteAlreadyExist);

        var PollExist = await _context.Polls.AnyAsync(q => q.Id == PollId && q.IsPublished && q.StartsAtAt <= DateOnly.FromDateTime(DateTime.UtcNow) && q.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow), cancellationToken);

        if (!PollExist)
            return Result.Failure<IEnumerable<QuestionResponse>>(PollErrors.PollNotFound);

        var CachedKey = $"AvailableQuestions_PollId_{PollId}";

        
        var Questions = await _hybridCache.GetOrCreateAsync<IEnumerable<QuestionResponse>>(
            CachedKey,
            async ct =>
            {
                return await _context.Questions
                    .Where(q => q.PollId == PollId && q.IsActive)
                    .Select(q => new QuestionResponse
                    (
                      q.Id,
                      q.Content,
                      q.Answers.Where(a => a.IsActive).Select(a => new AnswerResponse
                        (
                          a.Id,
                          a.Content
                        ))
                    )).AsNoTracking().ToListAsync(cancellationToken);
            }
        );

        return Result.Success<IEnumerable<QuestionResponse>>(Questions);
    }



    public async Task<Result<QuestionResponse>> GetQuestionAsync(int PollId, int id, CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions
            .SingleOrDefaultAsync(q => q.PollId == PollId && q.Id == id, cancellationToken);

        if (question is null)
            return Result.Failure<QuestionResponse>(QuestionErrors.QuestionNotFound);

        var questionResponse = new QuestionResponse
        (
            question.Id,
            question.Content,
            question.Answers.Select(a => new AnswerResponse(a.Id, a.Content))
        );

        return Result.Success(questionResponse);
    }

    public async Task<Result<QuestionResponse>> AddQuestionAsync(int PollId, QuestionRequest QuestionRequest, CancellationToken cancellationToken = default)
    {
        var PollExist = await _context.Polls.AnyAsync(q => q.Id == PollId , cancellationToken: cancellationToken);

        if (!PollExist)
            return Result.Failure<QuestionResponse>(PollErrors.PollNotFound);

        var questionIsExists = await _context.Questions.AnyAsync(x => x.Content == QuestionRequest.Content && x.PollId == PollId, cancellationToken: cancellationToken);

        if (questionIsExists)
            return Result.Failure<QuestionResponse>(QuestionErrors.RepeatedQuestionContent);

        var question = QuestionRequest.Adapt<Question>();
          question.PollId = PollId;
            await _context.Questions.AddAsync(question, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);


        await _hybridCache.RemoveAsync($"AvailableQuestions_PollId_{PollId}", cancellationToken);
        Console.WriteLine($"Cache removed for AvailableQuestions_PollId_{PollId}");

        return Result.Success(question.Adapt<QuestionResponse>());
    }

    public async Task<Result> UpdateQuestionAsync(int PollId, int id, QuestionRequest QuestionRequest, CancellationToken cancellationToken = default)
    {

        var question = await _context.Questions
            .SingleOrDefaultAsync(q => q.PollId == PollId && q.Id == id, cancellationToken);

        if (question is null)
            return Result.Failure(QuestionErrors.QuestionNotFound);

        question.Content = QuestionRequest.Content;

        // get new answers  from request
        var newAnswers = QuestionRequest.Answers.Except(question.Answers.Select(a => a.Content).ToList()).ToList();

        // add new answers to question
        foreach (var answerContent in newAnswers)
        {
            question.Answers.Add(new Answer { Content = answerContent });
        }

        foreach (var answer in question.Answers)
        {
            answer.IsActive = QuestionRequest.Answers.Contains(answer.Content);
        }

        await _context.SaveChangesAsync(cancellationToken);


        await _hybridCache.RemoveAsync($"AvailableQuestions_PollId_{PollId}", cancellationToken);
        Console.WriteLine($"Cache removed for AvailableQuestions_PollId_{PollId}");
        return Result.Success();
    }

    public async Task<Result> UpdateStatusAsync(int PollId, int id, CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions.SingleOrDefaultAsync(x => x.PollId == PollId && x.Id == id, cancellationToken);

        if (question is null)
            return Result.Failure(QuestionErrors.QuestionNotFound);

        question.IsActive = !question.IsActive;

        await _context.SaveChangesAsync(cancellationToken);


        await _hybridCache.RemoveAsync($"AvailableQuestions_PollId_{PollId}", cancellationToken);
        Console.WriteLine($"Cache removed for AvailableQuestions_PollId_{PollId}");
        return Result.Success();
    }

    
}
