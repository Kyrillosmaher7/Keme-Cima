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
        public async Task<Response<IEnumerable<DigitalContentAwardDTO>>> GetDigitalContentAwardsByDigitalContentAsync(Guid digitalContentId)
                            {
                                if (digitalContentId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<DigitalContentAwardDTO>>("Digital content ID cannot be empty.");
                                }
                                var isDigitalContentExist = await _digitalContentRepository.IsDigitalContentExist(digitalContentId);
                                if (!isDigitalContentExist)
                                {
                                    return _responseHandler.NotFound<IEnumerable<DigitalContentAwardDTO>>($"Digital content with ID '{digitalContentId}' not found.");
                                }
                                var awards = await _awardRepository.GetAwardsByDigitalContentAsync(digitalContentId);
                                if (awards == null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<DigitalContentAwardDTO>>($"No awards found for digital content with ID '{digitalContentId}'.");
                                }
                                var awardDTOs = _mapper.Map<IEnumerable<DigitalContentAwardDTO>>(awards);
                                return _responseHandler.Success<IEnumerable<DigitalContentAwardDTO>>(awardDTOs, "Digital content awards retrieved successfully.");
                            }
    }
}
