using Microsoft.AspNetCore.Http;
using SurveyBasket.BLL.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Errors;

public static class UserErrors
{
    public static readonly Error UserNotFound = new("User.NotFound", "The specified user was not found." , StatusCodes.Status404NotFound);
    public static readonly Error InvalidCredentials = new("User.InvalidCredentials", "The provided credentials are invalid.", StatusCodes.Status400BadRequest);
    public static readonly Error InvalidRefreshToken = new("User.InvalidRefreshToken", "The provided Refresh Token are invalid.", StatusCodes.Status400BadRequest);
    public static readonly Error UserAlreadyExists = new("User.AlreadyExists", "A user with the given identifier already exists.", StatusCodes.Status400BadRequest);
    public static readonly Error UnauthorizedAccess = new("User.UnauthorizedAccess", "You do not have permission to access this resource.", StatusCodes.Status401Unauthorized);
    public static readonly Error DuplicatedEmail =
       new("User.DuplicatedEmail", "Another user with the same email is already exists", StatusCodes.Status409Conflict);

    public static readonly Error EmailNotConfirmed =
        new("User.EmailNotConfirmed", "Email is not confirmed", StatusCodes.Status401Unauthorized);

    public static readonly Error InvalidCode =
        new("User.InvalidCode", "Invalid code", StatusCodes.Status401Unauthorized);

    public static readonly Error DuplicatedConfirmation =
        new("User.DuplicatedConfirmation", "Email already confirmed", StatusCodes.Status400BadRequest);
}
