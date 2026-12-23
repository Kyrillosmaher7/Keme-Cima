using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.ProjectedModels;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.IdentityModel.Tokens;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class CelebirtyService : ICelebirtyService
    {
        public async Task<Response<PaginatedResult<CelebirtyBaseDTO>>> GetCelebirtiesByDepartmentAsync(Guid DepartmentId, int PageNumber = 1, int PageSize = 20)
                            {
                                var celebirties = _celebirtyRepository.GetCelebritiesByDepartment(DepartmentId);
                                // if (celebirties is null || celebirties.IsNullOrEmpty())
                                // {
                                //     return _responseHandler.NotFound<PaginatedResult<CelebirtyBaseDTO>>("Celebirty not Found!");
                                // }
                                var projectedQuery = _mapper.ProjectTo<CelebirtyBaseDTO>(celebirties);
                                var paginatedResult = await projectedQuery.ToPaginatedListAsync(PageNumber, PageSize);
                                var celebirtyImages = await _imagesRepository.GetImagesByOwnersIds(paginatedResult.Data.Select(c => c.Id).ToList(), ImageOwnerType.Celebrity);
                                foreach (var celebirty in projectedQuery)
                                {
                                    celebirty.Images = _mapper.Map<IEnumerable<ImageDTO>>(celebirtyImages.GetValueOrDefault(celebirty.Id));
                                }
                                return _responseHandler.Success(paginatedResult, "Retrived Successfully!");
                            }
    }
}
