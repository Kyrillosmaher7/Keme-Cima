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
        public async Task<Response<IEnumerable<Department>>> GetAllDepartmentsAsync()
                            {
                                var departments = await _departmentRepository.GetAllAsync();

                                return _responseHandler.Success(departments);
                            }
    }
}
