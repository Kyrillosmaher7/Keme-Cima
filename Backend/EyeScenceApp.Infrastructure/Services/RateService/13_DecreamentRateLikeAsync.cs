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
        public async Task<Response<bool>> DecreamentRateLikeAsync(Guid rateId, string userId)
                            {
                                if (rateId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Rate ID is invalid.");
                                }
                                var rate = await _ratingRepository.GetByIdAsync(rateId);
                                if (rate == null)
                                {
                                    return _responseHandler.NotFound<bool>("Rate not found.");
                                }
                                var reaction = await _rateReactionsRepository.GetByUseReactOnRateAsync(userId, rateId);
                                if (reaction is null)
                                {
                                    return _responseHandler.BadRequest<bool>("No Reaction Exists");
                                }
                                await _rateReactionsRepository.DeleteAsync(reaction);
                                switch (reaction.ReactionType)
                                {
                                    case ReactionType.LIKE:
                                        rate.LikesCount--;
                                        break;
                                    case ReactionType.DISLIKE:
                                        rate.DislikesCount--;
                                        break;
                                }
                                await _rateReactionsRepository.SaveChangesAsync();
                                return _responseHandler.Success(true, "Rate like decremented successfully.");
                            }
    }
}
