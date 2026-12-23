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
        public async Task<Response<IEnumerable<CelebirtyWorkprojection>>> GetCelebirtyWorksAsync(Guid CelebirtyId)
                            {
                                var celebirty = await _celebirtyRepository.GetByIdAsync(CelebirtyId, false);
                                if (celebirty is null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<CelebirtyWorkprojection>>("Celebirty not Found!");
                                }
                                var celebirtyWork = await _celebirtyRepository.GetAllWorksForCelebirtyAsync(CelebirtyId);
                                return _responseHandler.Success(celebirtyWork, "Retrived Successfully!");
                            }
    }
}
