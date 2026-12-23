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
        public async Task<Response<bool>> RemoveAwardFromCelebrityAsync(Guid awardId, Guid celebirtyId, int Year)
                            {
                                if (awardId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Award ID cannot be empty.");
                                }
                                if (celebirtyId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Celebrity ID cannot be empty.");
                                }
                                if (Year <= 0)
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
                                var Removed = await _awardRepository.RemoveAwardFromCelebrityAsync(awardId, celebirtyId, Year);
                                if (!Removed)
                                {
                                    return _responseHandler.Failed<bool>("Failed to remove award from celebrity.");
                                }
                                return _responseHandler.Deleted<bool>(true, "Award removed from celebrity successfully.");
                            }
    }
}
