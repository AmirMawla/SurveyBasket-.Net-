namespace SurveyBasket.BLL.Dtos.AuthenticationDtos;

public record RegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName
);