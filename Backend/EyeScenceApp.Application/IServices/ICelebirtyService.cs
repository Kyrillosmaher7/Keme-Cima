
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Domain.ProjectedModels;
using EyeScenceApp.Domain.Wrappers;

namespace EyeScenceApp.Application.IServices
{
    public interface ICelebirtyService
    {
        Task<Response<CelebirtyBaseDTO>> GetCelebirtyByIdAsync(Guid Id);
        Task<Response<IEnumerable<CelebirtyBaseDTO>>> SearchCelebirtAsync(string SearchTerm);
        Task<Response<IEnumerable<CrewDTO>>> GetDigitalContentCrewAsync(Guid DigitalContentId);
        Task<Response<IEnumerable<CelebirtyWorkprojection>>> GetCelebirtyWorksAsync(Guid CelebirtyId);
        Task<Response<PaginatedResult<CelebirtyBaseDTO>>> GetCelebirtiesByDepartmentAsync(Guid DepartmentId, int PageNumber = 1, int PageSize = 20);

    }

}