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
        public async Task<Response<IEnumerable<AwardDTO>>> GetAllAwardsAsync()
                            {
                                var awards = await _awardRepository.GetAllAsync();
                                if (awards == null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<AwardDTO>>("No awards found.");
                                }
                                var awardDTOs = _mapper.Map<IEnumerable<AwardDTO>>(awards);
                                return _responseHandler.Success<IEnumerable<AwardDTO>>(awardDTOs, "Awards retrieved successfully.");
                            }
    }
}
