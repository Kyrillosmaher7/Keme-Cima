

using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Infrastructure.DbContext;
using EyeScenceApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Role>> GetRolesbydeptIdAsync(Guid DeptId)
        {
            var Roles = await _dbContext.DepartmentRoles.Where(d => d.DepartmentId == DeptId).ToListAsync(); ;
            return Roles;
        }

        public async Task<IEnumerable<Role>> GetRolesByNameAsync(string name)
        {
            var Roles = await _dbContext.DepartmentRoles.Where(d => d.Name.Contains(name)).ToListAsync(); ;
            return Roles;
        }
    }
}