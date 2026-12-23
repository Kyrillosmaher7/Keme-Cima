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
        public async Task<Response<IEnumerable<RateDTO>>> GetAllRatesOfDigitalContentAsync(Guid DigitalContentId)
                            {
                                if (DigitalContentId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<RateDTO>>("Digital Content ID is invalid.");
                                }

                                var rates = await _ratingRepository.GetAllRatesOfDigitalContentAsync(DigitalContentId);
                                if (rates == null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<RateDTO>>("No rates found for this digital content.");
                                }

                                var rateDtos = _mapper.Map<IEnumerable<RateDTO>>(rates);
                                return _responseHandler.Success(rateDtos);
                            }
    }
}
