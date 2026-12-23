using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Awards;
using EyeScenceApp.Application.DTOs.Awards.CelebirtyAwards;
using EyeScenceApp.Application.DTOs.Awards.DigitalContentAwards;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class AwardService : IAwardService
    {
        public async Task<Response<IEnumerable<CelebirtyAwardDTO>>> GetAwardsByCelebrityAsync(Guid celebirtyId)
                            {
                                if (celebirtyId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<CelebirtyAwardDTO>>("Celebrity ID cannot be empty.");
                                }
                                var CelebirtyExist = await _celebirtyRepository.GetByIdAsync(celebirtyId);
                                if (CelebirtyExist is  null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<CelebirtyAwardDTO>>($"Celebrity with ID '{celebirtyId}' not found.");
                                }
                                var awards = await _awardRepository.GetAwardsByCelebrityAsync(celebirtyId);
                                if (awards == null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<CelebirtyAwardDTO>>($"No awards found for celebrity with ID '{celebirtyId}'.");
                                }
                                var awardDTOs = _mapper.Map<IEnumerable<CelebirtyAwardDTO>>(awards);
                                return _responseHandler.Success<IEnumerable<CelebirtyAwardDTO>>(awardDTOs, "Celebrity awards retrieved successfully.");
                            }
    }
}
