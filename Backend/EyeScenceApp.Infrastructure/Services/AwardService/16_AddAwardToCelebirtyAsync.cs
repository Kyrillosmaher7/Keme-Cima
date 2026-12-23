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
        public async Task<Response<bool>> AddAwardToCelebirtyAsync(Guid awardId, Guid celebirtyId, int year)
                            {
                                if (awardId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Award ID cannot be empty.");
                                }
                                if (celebirtyId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Celebrity ID cannot be empty.");
                                }
                                if (year <= 0)
                                {
                                    return _responseHandler.BadRequest<bool>("Year cannot be zero.");
                                }
                                var CelebirtyExist = await _celebirtyRepository.GetByIdAsync(celebirtyId);
                                if (CelebirtyExist is null)
                                {
                                    return _responseHandler.NotFound<bool>($"Celebrity with ID '{celebirtyId}' not found.");
                                }
                                var award = await _awardRepository.GetByIdAsync(awardId);
                                if (award == null)
                                {
                                    return _responseHandler.NotFound<bool>($"Award with ID '{awardId}' not found.");
                                }
                                var Added = await _awardRepository.AddAwardToCelebirtyAsync(award, CelebirtyExist, year);
                                if (!Added)
                                {
                                    return _responseHandler.Failed<bool>("Failed to add award to celebrity.");
                                }
                                return _responseHandler.Success<bool>(true, "Award added to celebrity successfully.");
                            }
    }
}
