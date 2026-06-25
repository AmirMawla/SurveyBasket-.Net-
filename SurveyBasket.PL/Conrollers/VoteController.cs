
using SurveyBasket.BLL.Dtos.QuestionDtoes;
using SurveyBasket.BLL.Dtos.VoteDtos;
using SurveyBasket.BLL.Extensiond;

namespace SurveyBasket.PL.Conrollers;

[Route("api/Polls/{PollId}/[controller]")]
[ApiController]
[Authorize]
public class VoteController(IUnitOfWork unitOfWork) : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork  = unitOfWork;

    [HttpGet("Start")]
    public async Task<IActionResult> StartVote( [FromRoute]int PollId ,CancellationToken cancellationToken)
    {
        var Questions = await _unitOfWork.Questions.GetAvailableQuestionsAsync(PollId,User.GetUserId()!,cancellationToken);
        return Questions.IsSuccess ? 
            Ok(Questions.Value)
            :Questions.ToProblem();
    }

    [HttpPost()]
    public async Task<IActionResult> SaveVote([FromRoute] int PollId,[FromBody] VoteRequest voteRequest , CancellationToken cancellationToken)
    {
        var result = await _unitOfWork.Votes.SaveVoteAsync(PollId, User.GetUserId()! , voteRequest, cancellationToken);
        return result.IsSuccess ?
               Created()
            : result.ToProblem();
    }


    [HttpGet("Results")]
    public async Task<IActionResult> GetPollVotes([FromRoute] int PollId, CancellationToken cancellationToken)
    {
        var result = await _unitOfWork.Votes.GetPollVotesAsync(PollId, cancellationToken);
        return result.IsSuccess ?
            Ok(result.Value)
            : result.ToProblem();
    }

    [HttpGet("VotsPerDay")]
    public async Task<IActionResult> VotsPerDay([FromRoute] int PollId, CancellationToken cancellationToken)
    {
        var result = await _unitOfWork.Votes.GetVotesPerDayAsync(PollId, cancellationToken);
        return result.IsSuccess ?
            Ok(result.Value)
            : result.ToProblem();
    }

    [HttpGet("VotsPerQuestion")]
    public async Task<IActionResult> VotsPerQuestion([FromRoute] int PollId, CancellationToken cancellationToken)
    {
        var result = await _unitOfWork.Votes.GetVotesPerQuestionAsync(PollId, cancellationToken);
        return result.IsSuccess ?
            Ok(result.Value)
            : result.ToProblem();
    }
    

}
