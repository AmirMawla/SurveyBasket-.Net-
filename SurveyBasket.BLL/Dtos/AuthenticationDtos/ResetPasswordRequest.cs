namespace SurveyBasket.BLL.Dtos.AuthenticationDtos;

public record ResetPasswordRequest(
    string Email,
    string Code,
    string NewPassword
);