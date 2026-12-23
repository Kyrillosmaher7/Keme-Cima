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
        public async Task<Response<RateDTO>> UpdateRateAsync(UpdateRateDTO rateDto, string UserId)
                            {
                                if (rateDto == null)
                                    return _responseHandler.BadRequest<RateDTO>(
                                        "Rate DTO cannot be null.");

                                if (rateDto.Id == Guid.Empty)
                                    return _responseHandler.BadRequest<RateDTO>(
                                        "Rate ID is invalid.");

                                var user = await _userRepository.GetByIdAsync(UserId, true);

                                if (user == null)
                                    return _responseHandler.BadRequest<RateDTO>("User does not exist.");
                                var existingRate = await _ratingRepository.GetByIdAsync(rateDto.Id);

                                if (existingRate == null || existingRate.UserId != UserId)
                                    return _responseHandler.NotFound<RateDTO>("Rate not found.");

                                var oldDigitalContentId = existingRate.DigitalContentId;

                                _mapper.Map(rateDto, existingRate);

                                await _ratingRepository.UpdateAsync(existingRate);

                                await UpdateDigitalContentRatingAsync(oldDigitalContentId);

                                // If the rating can be moved to another DigitalContent,
                                // recalculate the new parent as well.
                                if (existingRate.DigitalContentId != oldDigitalContentId)
                                {
                                    await UpdateDigitalContentRatingAsync(
                                        existingRate.DigitalContentId);
                                }

                                var updatedRateDto = _mapper.Map<RateDTO>(existingRate);


                                return _responseHandler.Success(
                                    updatedRateDto,
                                    "Rate updated successfully.");
                            }
    }
}
