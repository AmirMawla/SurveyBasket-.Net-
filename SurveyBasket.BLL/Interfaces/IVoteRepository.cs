using SurveyBasket.BLL.Abstractions;
using SurveyBasket.BLL.Dtos.VoteDtos;
using SurveyBasket.DAL.Models;
using SurveyBasket.PL.Dtos.PollDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Interfaces;
public interface IVoteRepository : IBaseRepository<Vote>
{
    Task<Result> SaveVoteAsync( int PollId , string UserId ,VoteRequest voteRequest, CancellationToken cancellationToken = default);
    Task<Result<PollVotesResponse>> GetPollVotesAsync(int PollId, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<VotesPerDay>>> GetVotesPerDayAsync(int PollId, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<VotesPerQuestion>>> GetVotesPerQuestionAsync(int PollId, CancellationToken cancellationToken = default);
}
