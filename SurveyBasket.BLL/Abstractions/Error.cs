using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Abstractions;

public record Error(string Code ,string Description , int? StatusCode)
{
    public readonly static Error None = new(string.Empty, string.Empty, null);
}
