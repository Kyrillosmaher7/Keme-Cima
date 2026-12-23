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
        public async Task<Response<CelebirtyBaseDTO>> GetCelebirtyByIdAsync(Guid Id)
                            {
                                var celebirty = await _celebirtyRepository.GetByIdAsync(Id, false);
                                if (celebirty is null)
                                {
                                    return _responseHandler.NotFound<CelebirtyBaseDTO>("Celebirty not Found!");
                                }
                                var celebirtyImages = await _imagesRepository.GetImagesByOwnerId(celebirty.Id, ImageOwnerType.Celebrity);
                                var dto = _mapper.Map<CelebirtyBaseDTO>(celebirty);
                                dto.Images = _mapper.Map<IEnumerable<ImageDTO>>(celebirtyImages);
                                return _responseHandler.Success(dto, "Retrived Successfully!");
                            }
    }
}
