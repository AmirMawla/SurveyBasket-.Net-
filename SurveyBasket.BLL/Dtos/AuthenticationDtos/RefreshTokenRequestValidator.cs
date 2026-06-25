using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Dtos.AuthenticationDtos;
public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
{
        RuleFor(x => x.Token)
            .NotEmpty();

    RuleFor(x => x.RefreshToken)
        .NotEmpty();

}
}