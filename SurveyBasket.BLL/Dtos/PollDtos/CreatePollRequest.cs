namespace SurveyBasket.PL.Dtos.PollDtos;

public record CreatePollRequest
(
 string Title,
 string Summary,
 DateOnly StartsAtAt ,
 DateOnly EndsAt 
);
