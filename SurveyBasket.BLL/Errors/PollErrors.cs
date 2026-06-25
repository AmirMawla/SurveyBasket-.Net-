using Microsoft.AspNetCore.Http;
using SurveyBasket.BLL.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Errors;

public static class PollErrors
{
    public static readonly Error PollNotFound = new("Poll.NotFound", "The specified poll was not found.", StatusCodes.Status404NotFound);
    public static readonly Error InvalidPollData = new("Poll.InvalidData", "The provided poll data is invalid." , StatusCodes.Status400BadRequest);
    public static readonly Error PollAlreadyClosed = new("Poll.AlreadyClosed", "The poll has already been closed." , StatusCodes.Status409Conflict);
    public static readonly Error PollTitleAlreadyExist = new("Poll.RepeatedTitle", "The poll Title Already Exist.", StatusCodes.Status409Conflict);
    public static readonly Error UnauthorizedPollAccess = new("Poll.UnauthorizedAccess", "You do not have permission to access this poll." , StatusCodes.Status401Unauthorized);
}
