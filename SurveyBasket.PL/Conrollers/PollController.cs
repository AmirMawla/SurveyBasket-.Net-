

using ServiceProvider_BLL.Authentication.Filters;
using SurveyBasket.DAL.Abstractions.Consts;

namespace SurveyBasket.PL.NewFolder;
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PollController(IUnitOfWork unitOfWork) : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    [HttpGet]
    [HasPermission(Permissions.GetPolls)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var polls = await _unitOfWork.Polls.GetAllPollsAsync(cancellationToken);
        return polls.IsSuccess? Ok(polls.Value)
            :polls.ToProblem();
    }


    [HttpGet("Current")]
    [HasPermission(Permissions.GetPolls)]
    public async Task<IActionResult> GetCurrentPolls(CancellationToken cancellationToken)
    {
        var polls = await _unitOfWork.Polls.GetCurrentPollsAsync(cancellationToken);
        return polls.IsSuccess ?
             Ok(polls.Value)
            : polls.ToProblem();
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id , CancellationToken cancellationToken)
    { 
         var poll = await _unitOfWork.Polls.GetPollAsync(id , cancellationToken);
        return poll.IsSuccess ? Ok(poll.Value)
            : poll.ToProblem();
    }



    [HttpPost]
    public async Task<IActionResult> Add(CreatePollRequest Request , CancellationToken cancellationToken)
    {
        var newpoll = await _unitOfWork.Polls.AddPollAsync(Request, cancellationToken);
        return newpoll.IsSuccess ?CreatedAtAction(nameof(Get), new { Id = newpoll.Value.Id }, newpoll.Value)
            : newpoll.ToProblem();
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id , CreatePollRequest Request , CancellationToken cancellationToken)
    {
        var result =  await _unitOfWork.Polls.UpdatePollAsync(id, Request, cancellationToken);

        return  result.IsSuccess ? NoContent()
           : result.ToProblem();
    }



    [HttpDelete("{id}")] 
    public async Task<IActionResult> Delete(int id , CancellationToken cancellationToken)
    {
        var result = await _unitOfWork.Polls.DeletePollAsync(id, cancellationToken);

        return result.IsSuccess ? NoContent()
            : result.ToProblem();
    }



    [HttpPut("{id}/PublishStatus")]
    public async Task<IActionResult> UpdatePublishStatus(int id, CancellationToken cancellationToken)
    {
       
        var result = await _unitOfWork.Polls.UpdateIsBublishesStatusAsync(id, cancellationToken);

        return result.IsSuccess ? NoContent()
            : result.ToProblem();
    }

}
