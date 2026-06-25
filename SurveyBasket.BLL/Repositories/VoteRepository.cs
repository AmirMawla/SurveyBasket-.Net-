using Azure.Core;
using Microsoft.EntityFrameworkCore;
using SurveyBasket.BLL.Abstractions;
using SurveyBasket.BLL.Dtos.AnswerDtos;
using SurveyBasket.BLL.Dtos.QuestionDtoes;
using SurveyBasket.BLL.Dtos.VoteDtos;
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

namespace SurveyBasket.BLL.Repositories;

internal class VoteRepository(AppDbContext context) : BaseRepository<Vote>(context), IVoteRepository
{
    private readonly AppDbContext _context = context;
    public async Task<Result> SaveVoteAsync(int PollId, string UserId, VoteRequest voteRequest, CancellationToken cancellationToken = default)
    {
        var VoteExist = await _context.Votes.AnyAsync(v => v.PollId == PollId && v.UserId == UserId, cancellationToken: cancellationToken);
        if (VoteExist)
            return Result.Failure(VoteErrors.VoteAlreadyExist);

        var PollExist = await _context.Polls.AnyAsync(q => q.Id == PollId && q.IsPublished && q.StartsAtAt <= DateOnly.FromDateTime(DateTime.UtcNow) && q.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow), cancellationToken: cancellationToken);

        if (!PollExist)
            return Result.Failure(PollErrors.PollNotFound);

        var questions = await _context.Questions
            .Where(q => q.PollId == PollId && q.IsActive)
            .Select(q => q.Id)
            .ToListAsync(cancellationToken);

        var requestQuestions = voteRequest.VoteSelections.Select(x => x.QuestionId).ToList();

        if (!requestQuestions.SequenceEqual(questions))
            return Result.Failure(QuestionErrors.InvalidQuestionData);

        // Get active answers for the poll's active questions
        var activeAnswerMap = await _context.Answers
            .Where(a => questions.Contains(a.QuestionId) && a.IsActive)
            .GroupBy(a => a.QuestionId)
            .ToDictionaryAsync(g => g.Key, g => g.Select(a => a.Id).ToHashSet(), cancellationToken);

        // Validate each selection: answer must belong to the question and must be active
        foreach (var selection in voteRequest.VoteSelections)
        {
            if (!activeAnswerMap.TryGetValue(selection.QuestionId, out var validAnswerIds) ||
                !validAnswerIds.Contains(selection.AnswerId))
            {
                return Result.Failure(VoteErrors.InvalidVoteData);
            }
        }

        // All validations passed — create and save Vote with VoteAnswers
        var vote = new Vote
        {
            PollId = PollId,
            UserId = UserId,
            SubmittedOn = DateTime.UtcNow,
            VoteAnswers = voteRequest.VoteSelections
                .Select(s => new VoteAnswer { QuestionId = s.QuestionId, AnswerId = s.AnswerId })
                .ToList()
        };

        await _context.Votes.AddAsync(vote, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }


    public async Task<Result<PollVotesResponse>> GetPollVotesAsync(int PollId, CancellationToken cancellationToken = default)
    {
        var PollExist  = await _context.Polls.AnyAsync(p=>p.Id == PollId , cancellationToken);
        if (!PollExist) 
            return Result.Failure<PollVotesResponse>(PollErrors.PollNotFound);

        var Pollvotes = await _context.Polls.Where(p => p.Id == PollId)
              .Select(p => new PollVotesResponse(
                   p.Title,
                   p.Votes.Select(v => new UserVote(
                      $"{v.User.FirstName} {v.User.LastName}",
                              v.SubmittedOn,
                              v.VoteAnswers.Select(va => new QuestionAnswerResponse(
                                  va.Question.Content,
                                  va.Answer.Content
                                  ))
                               ))
                 )).SingleOrDefaultAsync(cancellationToken);

         if( Pollvotes is null )
            return Result.Failure<PollVotesResponse>(PollErrors.PollNotFound);

         return Result.Success(Pollvotes);
    }

    public async Task<Result<IEnumerable<VotesPerDay>>> GetVotesPerDayAsync(int PollId, CancellationToken cancellationToken = default)
    {
        var PollExist = await _context.Polls.AnyAsync(p => p.Id == PollId, cancellationToken);
        if (!PollExist)
            return Result.Failure<IEnumerable<VotesPerDay>>(PollErrors.PollNotFound);

        var votesPerDay = await _context.Votes.Where(v=> v.PollId == PollId)
                .GroupBy(g => new {Date = DateOnly.FromDateTime(g.SubmittedOn)})
                .Select(g => new VotesPerDay
                (
                    g.Key.Date , 
                    g.Count()
                )).ToListAsync(cancellationToken);



        return Result.Success<IEnumerable<VotesPerDay>>(votesPerDay);
    }

    public async Task<Result<IEnumerable<VotesPerQuestion>>> GetVotesPerQuestionAsync(int PollId, CancellationToken cancellationToken = default)
    {
        var PollExist = await _context.Polls.AnyAsync(p => p.Id == PollId, cancellationToken);
        if (!PollExist)
            return Result.Failure<IEnumerable<VotesPerQuestion>>(PollErrors.PollNotFound);

        var votesPerQuestion = await _context.VoteAnswers.Where(va=> va.Vote.PollId == PollId)
            .Select(va => new VotesPerQuestion
            (
                va.Question.Content ,
                va.Question.VoteAnswers
                    .GroupBy(g => new {AnswerId = g.AnswerId , AnsweContent = g.Answer.Content})
                    .Select(g => new VotesPerAnswer 
                    (
                        g.Key.AnsweContent , 
                        g.Count()
                    )
                    ))).ToListAsync(cancellationToken);


        return Result.Success<IEnumerable<VotesPerQuestion>>(votesPerQuestion);
    }
}
