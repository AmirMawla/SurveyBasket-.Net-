using Microsoft.AspNetCore.Authorization;

namespace ServiceProvider_BLL.Authentication.Filters;

public class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}