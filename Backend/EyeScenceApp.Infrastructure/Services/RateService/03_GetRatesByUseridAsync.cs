using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Rates;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class RateService : IRateService
    {
        public async Task<Response<IEnumerable<RateDTO>>> GetRatesByUseridAsync(string userId)
                            {
                                if (string.IsNullOrEmpty(userId))
                                {
                                    return _responseHandler.BadRequest<IEnumerable<RateDTO>>("User ID is invalid.");
                                }
                                var user = await _userRepository.GetByIdAsync(userId);
                                if (user == null)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<RateDTO>>("User does not exist.");
                                }
                                if (!user.IsRatingsPublic)
                                    return _responseHandler.Unauthorized<IEnumerable<RateDTO>>("This user's Rate List is private.");

                                var rates = await _ratingRepository.GetAllRatesByUserAsync(userId);
                                if (rates == null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<RateDTO>>("No rates found for this user.");
                                }

                                var rateDtos = _mapper.Map<IEnumerable<RateDTO>>(rates);
                                return _responseHandler.Success(rateDtos);
                            }
    }
}
