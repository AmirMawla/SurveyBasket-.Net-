using Microsoft.AspNetCore.Http;
using SurveyBasket.BLL.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Errors;

public static class RoleErrors
{
    public static readonly Error RoleNotFound = new("Role.NotFound", "The specified role was not found.", StatusCodes.Status404NotFound);
    public static readonly Error InvalidRoleData = new("Role.InvalidData", "The provided role data is invalid.", StatusCodes.Status400BadRequest);
    public static readonly Error RoleAlreadyExists = new("Role.AlreadyExists", "The role already exists.", StatusCodes.Status409Conflict);
    public static readonly Error UnauthorizedRoleAccess = new("Role.UnauthorizedAccess", "You do not have permission to access this role." , StatusCodes.Status401Unauthorized);
    public static readonly Error DuplicatedRole = new("Role.Duplicated", "A role with the same name already exists.", StatusCodes.Status409Conflict);
    public static readonly Error InvalidPermissions = new("Role.InvalidPermissions", "One or more provided permissions are invalid.", StatusCodes.Status400BadRequest);
}
