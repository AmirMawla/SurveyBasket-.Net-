using Hangfire;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SurveyBasket.BLL.Abstractions;
using SurveyBasket.BLL.Dtos.RoleDtos;
using SurveyBasket.BLL.Errors;
using SurveyBasket.BLL.Interfaces;
using SurveyBasket.DAL.Abstractions.Consts;
using SurveyBasket.DAL.Data;
using SurveyBasket.DAL.Models;
using SurveyBasket.PL.Dtos.PollDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Repositories;

internal class RoleRepository : BaseRepository<ApplicationRole>, IRoleRepository
{
    private readonly AppDbContext _context;
    private readonly RoleManager<ApplicationRole> _roleManager;
    public RoleRepository(AppDbContext context, RoleManager<ApplicationRole> roleManager) : base(context)
    {
        _context = context;
        _roleManager = roleManager;
    }


    public async Task<Result<IEnumerable<RoleResponse>>> GetAllRolesAsync(bool? includeDeleted = false, CancellationToken cancellationToken = default)
    {
        var roles = await _roleManager.Roles.Where(r => !r.IsDefault && (!r.IsDeleted || (includeDeleted.HasValue && includeDeleted.Value))).ToListAsync(cancellationToken);
        return Result.Success<IEnumerable<RoleResponse>>(roles.Adapt<IEnumerable<RoleResponse>>());
    }

    public async Task<Result<RoleResponse>> GetRoleByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role is null)
        {
            return Result.Failure<RoleResponse>(RoleErrors.RoleNotFound);
        }

        return Result.Success<RoleResponse>(role.Adapt<RoleResponse>());
    }

    public async Task<Result<RoleResponse>> AddRoleAsync(RoleRequest RoleRequest, CancellationToken cancellationToken = default)
    {
        var roleIsExists = await _roleManager.RoleExistsAsync(RoleRequest.Name);

        if (roleIsExists)
            return Result.Failure<RoleResponse>(RoleErrors.DuplicatedRole);

        var allowedPermissions = Permissions.GetAllPermissions();

        if (RoleRequest.Permissions.Except(allowedPermissions).Any())
            return Result.Failure<RoleResponse>(RoleErrors.InvalidPermissions);

        var role = new ApplicationRole
        {
            Name = RoleRequest.Name,
            ConcurrencyStamp = Guid.NewGuid().ToString()
        };

        var result = await _roleManager.CreateAsync(role);

        if (result.Succeeded)
        {
            var permissions = RoleRequest.Permissions
                .Select(x => new IdentityRoleClaim<string>
                {
                    ClaimType = Permissions.Type,
                    ClaimValue = x,
                    RoleId = role.Id
                });

            await _context.AddRangeAsync(permissions);
            await _context.SaveChangesAsync();

            var response = new RoleResponse(role.Id, role.Name, role.IsDeleted);

            return Result.Success(response);
        }

        var error = result.Errors.First();

        return Result.Failure<RoleResponse>(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));


    }

    public async Task<Result<RoleResponse>> UpdateRoleAsync(string id, RoleRequest RoleRequest, CancellationToken cancellationToken = default)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role is null)
            return Result.Failure<RoleResponse>(RoleErrors.RoleNotFound);

        var roleIsExists = await _roleManager.Roles.AnyAsync(x => x.Name == RoleRequest.Name && x.Id != id);

        if (roleIsExists)
            return Result.Failure<RoleResponse>(RoleErrors.DuplicatedRole);

        role.Name = RoleRequest.Name;

         var result = await _roleManager.UpdateAsync(role);

         if(result.Succeeded)
        {
            var oldpermissions = await _context.RoleClaims.Where(rc => rc.RoleId == role.Id && rc.ClaimType == Permissions.Type).Select(rc => rc.ClaimValue).ToListAsync(cancellationToken);

            var newpermissions = RoleRequest.Permissions.Except(oldpermissions).Select(x => new IdentityRoleClaim<string>
            {
                ClaimType = Permissions.Type,
                ClaimValue = x,
                RoleId = role.Id
            });

            var removedPermissions = oldpermissions.Except(RoleRequest.Permissions).ToList();

            await _context.RoleClaims.Where(rc => rc.RoleId == role.Id && rc.ClaimType == Permissions.Type && removedPermissions.Contains(rc.ClaimValue)).ExecuteDeleteAsync(cancellationToken);

            await _context.RoleClaims.AddRangeAsync(newpermissions, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
             
             var response = new RoleResponse(role.Id, role.Name, role.IsDeleted);
            return Result.Success(response);
        }

        var error = result.Errors.First();
        return Result.Failure<RoleResponse>(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
        

    }

    public async Task<Result> ToggleRoleAsync(string id, CancellationToken cancellationToken = default)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role is null)
            return Result.Failure<RoleResponse>(RoleErrors.RoleNotFound);
        
        role.IsDeleted = !role.IsDeleted;

        await _roleManager.UpdateAsync(role);
        return Result.Success();
    }


}
