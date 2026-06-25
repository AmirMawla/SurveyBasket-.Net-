using Microsoft.AspNetCore.Mvc;
using ServiceProvider_BLL.Authentication.Filters;
using SurveyBasket.BLL.Dtos.RoleDtos;
using SurveyBasket.DAL.Abstractions.Consts;

namespace SurveyBasket.PL.Conrollers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoleController(IUnitOfWork unitOfWork) : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;


    [HttpGet("")]
    [HasPermission(Permissions.GetRoles)]
    public async Task<IActionResult> GetAll([FromQuery] bool includeDisabled, CancellationToken cancellationToken)
    {
        var roles = await _unitOfWork.Roles.GetAllRolesAsync(includeDisabled, cancellationToken);
        return roles.IsSuccess ? Ok(roles.Value)
            : roles.ToProblem();
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRole([FromRoute] string id, CancellationToken cancellationToken)
    {
        var role = await _unitOfWork.Roles.GetRoleByIdAsync(id, cancellationToken);
        return role.IsSuccess ? Ok(role.Value)
            : role.ToProblem();
    }


    [HttpPost("")]
    [HasPermission(Permissions.AddRoles)]
    public async Task<IActionResult> AddRole([FromBody] RoleRequest roleRequest, CancellationToken cancellationToken)
    {
        var newRole = await _unitOfWork.Roles.AddRoleAsync(roleRequest, cancellationToken);
        return newRole.IsSuccess ? CreatedAtAction(nameof(GetRole), new { id = newRole.Value.Id }, newRole.Value)
            : newRole.ToProblem();
    }

    [HttpPut("{id}")]
    [HasPermission(Permissions.UpdateRoles)]
    public async Task<IActionResult> UpdateRole([FromRoute] string id, [FromBody] RoleRequest roleRequest, CancellationToken cancellationToken)
    {
        var result = await _unitOfWork.Roles.UpdateRoleAsync(id, roleRequest, cancellationToken);
        return result.IsSuccess ? Ok(result.Value)
            : result.ToProblem();

    }


    [HttpPut("{id}/toggle-status")]
    [HasPermission(Permissions.UpdateRoles)]
    public async Task<IActionResult> ToggleStatus([FromRoute] string id)
    {
        var result = await _unitOfWork.Roles.ToggleRoleAsync(id);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

}
