

using Microsoft.AspNetCore.Identity.Data;

namespace SurveyBasket.PL.Conrollers;
[Route("[controller]")]
[ApiController]
public class AuthController(IAuthRepository authRepository) : ControllerBase
{
    private readonly IAuthRepository _authRepository = authRepository;

    [HttpPost]
   public async Task<IActionResult> LogIn(LogInRequest logInRequest , CancellationToken cancellationToken)
    {
      var response =   await _authRepository.LogIn(logInRequest.Email, logInRequest.Password, cancellationToken);

        return response.IsSuccess ? Ok(response.Value)
             : response.ToProblem();
    }

    [HttpPost("Refresh")]
    public async Task<IActionResult>  RefreshToken(RefreshTokenRequest refreshTokenRequest, CancellationToken cancellationToken)
    {
        var response = await _authRepository.GetRefreshToken(refreshTokenRequest.Token, refreshTokenRequest.RefreshToken, cancellationToken);

        return response.IsSuccess ? Ok(response.Value)
             : response.ToProblem();
    }

    [HttpPut("Revoke-Refresh-Token")]
    public async Task<IActionResult> RevokeRefreshToken(RefreshTokenRequest refreshTokenRequest, CancellationToken cancellationToken)
    {
        var result = await _authRepository.RevokeRefreshToken(refreshTokenRequest.Token, refreshTokenRequest.RefreshToken, cancellationToken);

        return result.IsSuccess ? NoContent()
            : result.ToProblem();
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] BLL.Dtos.AuthenticationDtos.RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await _authRepository.RegisterAsync(request, cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromBody] BLL.Dtos.AuthenticationDtos.ConfirmEmailRequest request, CancellationToken cancellationToken)
    {
        var result = await _authRepository.ConfirmEmailAsync(request);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpPost("resend-confirmation-email")]
    public async Task<IActionResult> ResendConfirmationEmail([FromBody] BLL.Dtos.AuthenticationDtos.ResendConfirmationEmailRequest request, CancellationToken cancellationToken)
    {
        var result = await _authRepository.ResendConfirmationEmailAsync(request);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }



    [HttpPost("forget-password")]
    public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordRequest request)
    {
        var result = await _authRepository.SendResetPasswordCodeAsync(request.Email);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] BLL.Dtos.AuthenticationDtos.ResetPasswordRequest request)
    {
        var result = await _authRepository.ResetPasswordAsync(request);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

}
