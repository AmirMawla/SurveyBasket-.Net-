using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Dtos.QuestionDtoes;

public class QuestionRequestValidator : AbstractValidator<QuestionRequest>
{
    public QuestionRequestValidator()
    {
        RuleFor(q => q.Content)
            .NotEmpty()
            .WithMessage("Question content is required.")
            .Length(3,1000)
            .WithMessage("Question content must be between 3, 1000 characters.");

        RuleFor(q=>q.Answers)
            .NotNull()
            .WithMessage("Answers collection cannot be null.");

        RuleFor(q => q.Answers)
            .Must(answers => answers != null && answers.Count >= 2)
            .WithMessage("At least two answers are required.")
            .When(q => q.Answers != null);


        RuleFor(q => q.Answers)
            .Must(answers => answers.Distinct().Count() == answers.Count)
            .WithMessage("Answer Must be Unique for the Queston")
            .When(q => q.Answers != null);
    }
}
