namespace SurveyBasket.BLL.Dtos.Users;

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword
);