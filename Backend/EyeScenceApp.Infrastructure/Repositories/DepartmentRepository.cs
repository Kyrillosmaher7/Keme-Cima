

using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Infrastructure.DbContext;
using EyeScenceApp.Infrastructure.Repositories;

namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public class DepartmentRepository :GenericRepository<Department>, IDepartmentRepository 
    {
        public DepartmentRepository(ApplicationDbContext context) : base(context)
        {
        }
        public Task<IEnumerable<Department>> GetDepartmentsByNameAsync(string name)
        {
            var departments =  _dbContext.Departments.Where(d => d.Name.Contains(name));
            return Task.FromResult(departments.AsEnumerable());
        }
    }
}