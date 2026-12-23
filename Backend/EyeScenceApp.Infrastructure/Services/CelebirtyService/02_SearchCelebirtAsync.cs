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
        public async Task<Response<IEnumerable<CelebirtyBaseDTO>>> SearchCelebirtAsync(string SearchTerm)
                            {
                                var celebirties = await _celebirtyRepository.GetCelebritiesByNameAsync(SearchTerm);
                                if (celebirties is null || celebirties.IsNullOrEmpty())
                                {
                                    return _responseHandler.NotFound<IEnumerable<CelebirtyBaseDTO>>("Celebirty not Found!");
                                }
                                var celebirtyImages = await _imagesRepository.GetImagesByOwnersIds(celebirties.Select(c => c.Id).ToList(), ImageOwnerType.Celebrity);
                                var dtos = _mapper.Map<IEnumerable<CelebirtyBaseDTO>>(celebirties);
                                foreach (var celebirty in dtos)
                                {
                                    celebirty.Images = _mapper.Map<IEnumerable<ImageDTO>>(celebirtyImages.GetValueOrDefault(celebirty.Id));
                                }
                                return _responseHandler.Success(dtos, "Retrived Successfully!");
                            }
    }
}
