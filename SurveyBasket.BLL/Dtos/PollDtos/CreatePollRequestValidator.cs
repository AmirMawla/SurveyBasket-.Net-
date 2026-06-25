using FluentValidation;

namespace SurveyBasket.PL.Dtos.PollDtos;

public class CreatePollRequestValidator : AbstractValidator<CreatePollRequest>
{
    public CreatePollRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Please ensure you have entered {PropertyName}")
            .Length(3, 100);


        RuleFor(x => x.Summary)
            .NotEmpty()
            .WithMessage("Please ensure you have entered {PropertyName}")
            .Length(3, 1500);

        RuleFor(x => x.StartsAtAt)
            .NotEmpty()
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("{PropertyName} must be today or later.");


        RuleFor(x => x.EndsAt)
            .Must((model, endsAt) => endsAt >= model.StartsAtAt)
            .WithMessage("{PropertyName} must be on or after StartsAtAt.");

    }
}
