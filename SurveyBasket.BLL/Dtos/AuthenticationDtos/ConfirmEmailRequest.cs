namespace SurveyBasket.BLL.Dtos.AuthenticationDtos;

public record ConfirmEmailRequest(
    string UserId,
    string Code
);