namespace SurveyBasket.BLL.Dtos.Users;

public record UserProfileResponse(
    string Email,
    string UserName,
    string FirstName,
    string LastName
);