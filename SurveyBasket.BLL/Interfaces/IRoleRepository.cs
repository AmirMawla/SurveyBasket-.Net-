using SurveyBasket.BLL.Abstractions;
using SurveyBasket.BLL.Dtos.RoleDtos;
using SurveyBasket.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Interfaces;
public interface IRoleRepository : IBaseRepository<ApplicationRole>
{
   Task<Result<IEnumerable<RoleResponse>>> GetAllRolesAsync( bool? includeDeleted= false , CancellationToken cancellationToken = default);
   Task<Result<RoleResponse>> GetRoleByIdAsync(string id, CancellationToken cancellationToken = default);

   Task<Result<RoleResponse>> AddRoleAsync(RoleRequest RoleRequest, CancellationToken cancellationToken = default);

   Task<Result<RoleResponse>> UpdateRoleAsync(string id, RoleRequest RoleRequest, CancellationToken cancellationToken = default);

   Task<Result> ToggleRoleAsync(string id, CancellationToken cancellationToken = default);
}
