using Microsoft.AspNetCore.Http;
using SurveyBasket.BLL.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Errors;

public static class VoteErrors
{
    public static readonly Error VoteNotFound = new("Vote.NotFound", "The specified Vote was not found.", StatusCodes.Status404NotFound);
    public static readonly Error InvalidVoteData = new("Vote.InvalidData", "The provided Vote data is invalid.", StatusCodes.Status400BadRequest);
    public static readonly Error VoteAlreadyExist = new("Vote.AlreadyExist", "The Vote has already Exist For You.", StatusCodes.Status409Conflict);
    public static readonly Error UnauthorizedVoteAccess = new("Vote.UnauthorizedAccess", "You do not have permission to access this poll." , StatusCodes.Status401Unauthorized);
}
