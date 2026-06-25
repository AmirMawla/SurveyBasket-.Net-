using FluentValidation;
using FluentValidation.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Dtos.VoteDtos;

public class VoteRequestValidator :AbstractValidator<VoteRequest>
{
    public VoteRequestValidator()
    {
        RuleFor(x => x.VoteSelections)
            .NotEmpty()
            .WithMessage("You Should Make votes");

        RuleForEach(x=>x.VoteSelections).SetInheritanceValidator(v=>v.Add(new VoteAnswerRequestValidator()));
    } 
}
