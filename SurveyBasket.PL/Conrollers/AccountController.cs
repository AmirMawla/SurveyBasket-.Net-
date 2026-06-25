using SurveyBasket.BLL.Dtos.Users;
using SurveyBasket.BLL.Extensiond;

namespace SurveyBasket.PL.Conrollers;

[Route("me")]
[ApiController]
[Authorize]
public class AccountController(IUnitOfWork unitOfWork) : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    [HttpGet("")]
    public async Task<IActionResult> Info()
    {
        var result = await _unitOfWork.Users.GetProfileAsync(User.GetUserId()!);

        return Ok(result.Value);
    }

    [HttpPut("info")]
    public async Task<IActionResult> Info([FromBody] UpdateProfileRequest request)
    {
        await _unitOfWork.Users.UpdateProfileAsync(User.GetUserId()!, request);

        return NoContent();
    }

    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var result = await _unitOfWork.Users.ChangePasswordAsync(User.GetUserId()!, request);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}