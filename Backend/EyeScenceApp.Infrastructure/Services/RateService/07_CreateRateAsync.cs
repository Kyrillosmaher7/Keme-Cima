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
        public async Task<Response<RateDTO>> CreateRateAsync(CreateRateDTO rateDto)
                            {
                                if (rateDto == null)
                                    return _responseHandler.BadRequest<RateDTO>(
                                        "Rate DTO cannot be null.");

                                if (string.IsNullOrEmpty(rateDto.UserId))
                                    return _responseHandler.BadRequest<RateDTO>(
                                        "User ID is invalid.");

                                var user = await _userRepository.GetByIdAsync(rateDto.UserId, true);

                                if (user == null)
                                    return _responseHandler.BadRequest<RateDTO>("User does not exist.");

                                var rate = _mapper.Map<Rate>(rateDto);

                                await _ratingRepository.AddAsync(rate);

                                await UpdateDigitalContentRatingAsync(rate.DigitalContentId);

                                var createdRateDto = _mapper.Map<RateDTO>(rate);
                                createdRateDto.UserName = user.UserName;
                                user.IncreaseRatesCount();
                                await _ratingRepository.SaveChangesAsync();

                                return _responseHandler.Created(
                                    createdRateDto,
                                    "Rate created successfully.");
                            }
    }
}
