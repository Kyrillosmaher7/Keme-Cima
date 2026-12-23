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
        public async Task<Response<bool>> DeleteRateAsync(Guid rateId, string UserId)
        {
            if (rateId == Guid.Empty)
                return _responseHandler.BadRequest<bool>("Rate ID is invalid.");

            var rate = await _ratingRepository.GetByIdAsync(rateId);

            if (rate == null || rate.UserId != UserId)
                return _responseHandler.NotFound<bool>("Rate not found.");
            var user = await _userRepository.GetByIdAsync(UserId, true);

            if (user == null)
                return _responseHandler.BadRequest<bool>("User does not exist.");

            var digitalContentId = rate.DigitalContentId;

            await _ratingRepository.DeleteAsync(rate);

            await UpdateDigitalContentRatingAsync(digitalContentId);
            user.DecreaseRatesCount();
            await _ratingRepository.SaveChangesAsync();
            return _responseHandler.Success(
                true,
                "Rate deleted successfully.");
        }
    }
}
