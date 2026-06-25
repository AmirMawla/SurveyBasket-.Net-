namespace SurveyBasket.PL.Dtos.PollDtos;

public record PollResponse
(
 int Id ,
 string Title ,
 string Summary,
 bool IsPublished ,
 DateOnly StartsAtAt ,
 DateOnly EndsAt 
);
