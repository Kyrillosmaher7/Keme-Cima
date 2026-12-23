
using EyeScenceApp.Domain.Bases;
using EyeScenceApp.Domain.Entities;

namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public interface IRoleRepository : IGenericRepository<Role>
    {
        public Task<IEnumerable<Role>> GetRolesByNameAsync(string name);
        public Task<IEnumerable<Role>> GetRolesbydeptIdAsync(Guid DeptId);
    }
}