using Microsoft.AspNetCore.Http;
using SurveyBasket.BLL.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Errors;

public static class QuestionErrors
{
    public static readonly Error QuestionNotFound = new("Question.NotFound", "The specified Question was not found.", StatusCodes.Status404NotFound);
    public static readonly Error InvalidQuestionData = new("Question.InvalidData", "The provided Question data is invalid.", StatusCodes.Status400BadRequest);
    public static readonly Error RepeatedQuestionContent = new("Question.RepeatedContent", "The Question Content Is Used Before For That Poll.", StatusCodes.Status409Conflict);
    public static readonly Error UnauthorizedQuestionAccess = new("Question.UnauthorizedAccess", "You do not have permission to access this Question.", StatusCodes.Status401Unauthorized);
}
