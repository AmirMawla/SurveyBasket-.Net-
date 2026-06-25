using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Dtos.VoteDtos;

public class VoteAnswerRequestValidator : AbstractValidator<VoteAnswerRequest>
{
    public VoteAnswerRequestValidator()
    {
        RuleFor(x => x.QuestionId)
            .GreaterThan(0)
            .WithMessage("{property} should be greater than 0");



        RuleFor(x => x.AnswerId)
            .GreaterThan(0)
            .WithMessage("{property} should be greater than 0");
           
    }
}
