
using EyeScenceApp.Domain.Bases;
using EyeScenceApp.Domain.Entities;

namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        public Task<IEnumerable<Department>> GetDepartmentsByNameAsync(string name);
    }
}