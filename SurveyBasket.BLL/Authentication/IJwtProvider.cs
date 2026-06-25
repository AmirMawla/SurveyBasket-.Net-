
using SurveyBasket.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceProvider_BLL.Authentication
{
    public interface IJwtProvider
    {
        (string token, int expiresIn) GenerateToken(ApplicationUser applicationUser , IEnumerable<string> roles , IEnumerable<string> permissions);
        string? ValidateToken(string token);
    }
}
