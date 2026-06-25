
using SurveyBasket.BLL.Dtos.QuestionDtoes;

namespace SurveyBasket.PL.Conrollers;

[Route("api/Polls/{PollId}/[controller]")]
[ApiController]
[Authorize]
public class QuestionController(IUnitOfWork unitOfWork) : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork  = unitOfWork;

    [HttpGet]
    public async Task<IActionResult> GetAll( [FromRoute]int PollId ,CancellationToken cancellationToken)
    {
        var Questions = await _unitOfWork.Questions.GetAllQuestionsAsync(PollId,cancellationToken);
        return Questions.IsSuccess ? 
            Ok(Questions.Value)
            :Questions.ToProblem();
    }



    [HttpGet("{id}")]
    public async Task<IActionResult> Get([FromRoute] int PollId, [FromRoute]int id, CancellationToken cancellationToken)
    {
        var Question = await _unitOfWork.Questions.GetQuestionAsync(PollId , id, cancellationToken);
        return Question.IsSuccess ?
              Ok(Question.Value)
            : Question.ToProblem();
    }



    [HttpPost]
    public async Task<IActionResult> Add([FromRoute] int PollId , [FromBody] QuestionRequest Request, CancellationToken cancellationToken)
    {
        var newQuestion = await _unitOfWork.Questions.AddQuestionAsync(PollId, Request, cancellationToken);
        return newQuestion.IsSuccess ? 
            CreatedAtAction(nameof(Get), new { PollId, newQuestion.Value.Id }, newQuestion.Value)
            : newQuestion.ToProblem();
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int PollId, [FromRoute]int id,[FromBody] QuestionRequest Request, CancellationToken cancellationToken)
    {
        var result = await _unitOfWork.Questions.UpdateQuestionAsync(PollId, id, Request, cancellationToken);

        return result.IsSuccess ? NoContent()
           : result.ToProblem();
    }



    //[HttpDelete("{id}")]
    //public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    //{
    //    var result = await _unitOfWork.Polls.DeletePollAsync(id, cancellationToken);

    //    return result.IsSuccess ? NoContent()
    //        : result.ToProblem();
    //}



    [HttpPut("{id}/Status")]
    public async Task<IActionResult> UpdateStatus([FromRoute] int PollId  ,[FromRoute]int id, CancellationToken cancellationToken)
    {

        var result = await _unitOfWork.Questions.UpdateStatusAsync(PollId, id, cancellationToken);

        return result.IsSuccess ? NoContent()
            : result.ToProblem();
    }
}
