using Microsoft.AspNetCore.Authorization;

namespace ServiceProvider_BLL.Authentication.Filters;

public class HasPermissionAttribute(string permission) : AuthorizeAttribute(permission)
{
}