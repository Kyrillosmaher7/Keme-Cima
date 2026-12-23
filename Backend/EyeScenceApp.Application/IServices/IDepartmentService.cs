
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Domain.Entities;

namespace EyeScenceApp.Application.IServices
{
    public interface IDepartmentService
    {
        Task<Response<Department>> GetDepartmentByIdAsync(Guid Id);
        Task<Response<IEnumerable<Department>>> GetAllDepartmentsAsync();
        Task<Response<IEnumerable<Role>>> GetDepartmentRolesAsync(Guid DepartmentId);
        
        
        
    }
    
}