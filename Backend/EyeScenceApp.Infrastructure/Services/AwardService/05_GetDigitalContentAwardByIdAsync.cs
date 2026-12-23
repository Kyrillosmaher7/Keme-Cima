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
        public async Task<Response<DigitalContentAwardDTO>> GetDigitalContentAwardByIdAsync(Guid awardId)
                            {
                                if (awardId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<DigitalContentAwardDTO>("Award ID cannot be empty.");
                                }
                                var award = await _awardRepository.GetDigitalContentAwardByIdAsync(awardId);
                                if (award == null)
                                {
                                    return _responseHandler.NotFound<DigitalContentAwardDTO>($"Digital content award with ID '{awardId}' not found.");
                                }
                                var awardDTO = _mapper.Map<DigitalContentAwardDTO>(award);
                                return _responseHandler.Success<DigitalContentAwardDTO>(awardDTO, "Digital content award retrieved successfully.");

                            }
    }
}
