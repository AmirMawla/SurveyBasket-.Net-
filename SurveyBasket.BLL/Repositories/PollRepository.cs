using Hangfire;
using Mapster;
using Microsoft.EntityFrameworkCore;
using SurveyBasket.BLL.Abstractions;
using SurveyBasket.BLL.Errors;
using SurveyBasket.BLL.Interfaces;
using SurveyBasket.DAL.Data;
using SurveyBasket.DAL.Models;
using SurveyBasket.PL.Dtos.PollDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Repositories;
internal class PollRepository : BaseRepository<Poll> , IPollRepository
{
    private readonly AppDbContext _context;
    private readonly INotificationRepository _notificationRepository;
    public PollRepository(AppDbContext context, INotificationRepository notificationRepository) : base(context)
    {
        _context = context;
        _notificationRepository = notificationRepository;
    }


    public async Task<Result<IEnumerable<PollResponse>>> GetAllPollsAsync(CancellationToken cancellationToken = default)
    {
        var Polls = await GetAllAsync(cancellationToken);
        if (Polls == null || !Polls.Any())
            return Result.Failure<IEnumerable<PollResponse>>(PollErrors.PollNotFound);

        return Result.Success(Polls.Adapt<IEnumerable<PollResponse>>());

    }

    public async Task<Result<IEnumerable<PollResponse>>> GetCurrentPollsAsync(CancellationToken cancellationToken = default)
    {
        var Polls = await _context.Polls.Where(p=>p.IsPublished && p.StartsAtAt <= DateOnly.FromDateTime(DateTime.UtcNow) && p.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow)).ToListAsync(cancellationToken);
        if (Polls == null || !Polls.Any())
            return Result.Failure<IEnumerable<PollResponse>>(PollErrors.PollNotFound);

        return Result.Success(Polls.Adapt<IEnumerable<PollResponse>>());
    }

    public async Task<Result<PollResponse>> GetPollAsync(int id, CancellationToken cancellationToken = default)
    {
        var poll = await GetAsync(id, cancellationToken);

        if (poll == null)
            return Result.Failure<PollResponse>(PollErrors.PollNotFound);

        return Result.Success(poll.Adapt<PollResponse>());
    }

    public async Task<Result<PollResponse>> AddPollAsync(CreatePollRequest createPollRequest, CancellationToken cancellationToken = default)
    {

        var isacceptable = await _context.Polls.AnyAsync(p => p.Title == createPollRequest.Title , cancellationToken);
          if (isacceptable)
            return Result.Failure<PollResponse>(PollErrors.PollTitleAlreadyExist);

        var poll = await AddAsync(createPollRequest.Adapt<Poll>());

       if (poll == null)
            return Result.Failure<PollResponse>(PollErrors.InvalidPollData);

        return Result.Success(poll.Adapt<PollResponse>());
    }

    public async Task<Result> UpdateIsBublishesStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var existingEntity = await GetAsync(id, cancellationToken);
        if (existingEntity == null)
            return Result.Failure(PollErrors.PollNotFound);

        existingEntity.IsPublished = !existingEntity.IsPublished;
        await _context.SaveChangesAsync();

        if (existingEntity.IsPublished && existingEntity.StartsAtAt == DateOnly.FromDateTime(DateTime.UtcNow))
            BackgroundJob.Enqueue(() => _notificationRepository.SendNewPollsNotification(existingEntity.Id));

        return Result.Success();
    }
    public async Task<Result> DeletePollAsync(int id, CancellationToken cancellationToken = default)
    {
        var existingEntity = await GetAsync(id, cancellationToken);
        if (existingEntity == null)
            return Result.Failure(PollErrors.PollNotFound);

        await DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> UpdatePollAsync(int id, CreatePollRequest createPollRequest, CancellationToken cancellationToken = default)
    {
        var existingEntity = await GetAsync(id, cancellationToken);
        if (existingEntity == null)
            return Result.Failure(PollErrors.PollNotFound);

        var isacceptable = await _context.Polls.AnyAsync(p => p.Title == createPollRequest.Title && p.Id != id, cancellationToken);
        if (isacceptable)
            return Result.Failure(PollErrors.PollTitleAlreadyExist);

        existingEntity.Title = createPollRequest.Title;
        existingEntity.Summary = createPollRequest.Summary;
        existingEntity.StartsAtAt = createPollRequest.StartsAtAt;
        existingEntity.EndsAt = createPollRequest.EndsAt;
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

   
}
