namespace SurveyBasket.BLL.Dtos.AuthenticationDtos;

public record AuthResponse
(
    string Id ,
    string Email , 
    String FirstName ,
    String LastName ,
    string Token ,
    int ExpiresIn,
    string RefreshToken,
    DateTime RefreshTokenExpiration 
);
