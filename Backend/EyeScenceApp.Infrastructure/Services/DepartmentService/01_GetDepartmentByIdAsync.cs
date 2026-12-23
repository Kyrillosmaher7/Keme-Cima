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
        public async Task<Response<Department>> GetDepartmentByIdAsync(Guid Id)
                            {
                                var dept = await _departmentRepository.GetByIdAsync(Id);
                                if (dept is null)
                                {
                                    return _responseHandler.NotFound<Department>("No Such Department Exists");
                                }
                                return _responseHandler.Success(dept);
                            }
    }
}
