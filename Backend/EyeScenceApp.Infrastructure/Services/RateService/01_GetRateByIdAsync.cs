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
        public async Task<Response<RateDTO>> GetRateByIdAsync(Guid rateId)
                            {
                                if (rateId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<RateDTO>("Rate ID is invalid.");
                                }

                                var rate = await _ratingRepository.GetByIdAsync(rateId);
                                if (rate == null)
                                {
                                    return _responseHandler.NotFound<RateDTO>("Rate not found.");
                                }

                                var rateDto = _mapper.Map<RateDTO>(rate);
                                return _responseHandler.Success(rateDto);
                            }
    }
}
