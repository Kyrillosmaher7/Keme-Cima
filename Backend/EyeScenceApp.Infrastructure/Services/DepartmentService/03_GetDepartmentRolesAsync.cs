using System.Data.Common;
using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class DepartmentService : IDepartmentService
    {
        public async Task<Response<IEnumerable<Role>>> GetDepartmentRolesAsync(Guid DepartmentId)
                            {
                                var is_dept_exits = await _departmentRepository.isExists(DepartmentId);
                                if (!is_dept_exits)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<Role>>("No Such Department Exists");
                                }
                                var roles = await _roleRepository.GetRolesbydeptIdAsync(DepartmentId);

                                return _responseHandler.Success(roles);
                            }
    }
}
