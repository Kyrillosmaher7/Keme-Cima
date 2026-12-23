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
        public async Task<Response<Guid>> IncreamentRateLikeAsync(LikeRateDto dto)
                            {
                                if (dto.RateId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<Guid>("Rate ID is invalid.");
                                }
                                // check if rate exists
                                var rate = await _ratingRepository.GetByIdAsync(dto.RateId, true);
                                if (rate == null)
                                {
                                    return _responseHandler.NotFound<Guid>("Rate not found.");
                                }
                                // check if the rate belongs to same user
                                if (rate.UserId == dto.UserId)
                                {
                                    return _responseHandler.BadRequest<Guid>("Can't react to your own review ");
                                }
                                // check if user already react 
                                var oldReact = await _rateReactionsRepository.GetByUseReactOnRateAsync(dto.UserId, dto.RateId);
                                // if already Exists
                                if (oldReact is not null)
                                {
                                    if (oldReact.ReactionType == dto.Reaction)
                                    {

                                        return _responseHandler.Success(oldReact.Id, "Already Reacted");
                                    }
                                    else
                                    {
                                        oldReact.switchType(dto.Reaction);
                                        await _rateReactionsRepository.SaveChangesAsync();
                                        return _responseHandler.Success(oldReact.Id, "React Type Switched !");
                                    }
                                }
                                // no previous React 
                                var newReact = HandleCreateReaction(rate, dto.UserId, dto.Reaction);
                                await _rateReactionsRepository.SaveChangesAsync();
                                return _responseHandler.Success(newReact.Id, "Rate like incremented successfully.");
                            }
    }
}
