using SurveyBasket.BLL.Abstractions;
using SurveyBasket.DAL.Models;
using SurveyBasket.PL.Dtos.PollDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Interfaces;
public interface IPollRepository : IBaseRepository<Poll>
{
    Task<Result> UpdateIsBublishesStatusAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<PollResponse>>> GetAllPollsAsync( CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<PollResponse>>> GetCurrentPollsAsync(CancellationToken cancellationToken = default);
    Task<Result<PollResponse>> GetPollAsync(int id ,CancellationToken cancellationToken = default);
    Task<Result<PollResponse>> AddPollAsync(CreatePollRequest createPollRequest, CancellationToken cancellationToken = default);
    Task<Result> UpdatePollAsync(int id, CreatePollRequest createPollRequest , CancellationToken cancellationToken = default);
    Task<Result> DeletePollAsync(int id, CancellationToken cancellationToken = default);
}
