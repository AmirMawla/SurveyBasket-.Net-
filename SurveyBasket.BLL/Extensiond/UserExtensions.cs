using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Extensiond;

public static class UserExtensions
{
    public static string? GetUserId(this ClaimsPrincipal User)
              => User.FindFirstValue(ClaimTypes.NameIdentifier);
}
