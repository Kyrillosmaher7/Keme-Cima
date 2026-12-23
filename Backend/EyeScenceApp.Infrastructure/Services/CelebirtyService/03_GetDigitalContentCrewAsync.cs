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
        public async Task<Response<IEnumerable<CrewDTO>>> GetDigitalContentCrewAsync(Guid DigitalContentId)
                            {
                                var digitalContent = await _digitalContentRepository.IsDigitalContentExist(DigitalContentId);
                                if (!digitalContent)
                                {
                                    return _responseHandler.NotFound<IEnumerable<CrewDTO>>("DigitalContent not Found!");
                                }
                                var celebirties = await _celebirtyRepository.GetDigitalContentCrewAsync(DigitalContentId);
                                if (celebirties is null || celebirties.IsNullOrEmpty())
                                {
                                    return _responseHandler.NotFound<IEnumerable<CrewDTO>>("Celebirty not Found!");
                                }
                                var dtos = _mapper.Map<IEnumerable<CrewDTO>>(celebirties);

                                return _responseHandler.Success(dtos, "Retrived Successfully!");
                            }
    }
}
