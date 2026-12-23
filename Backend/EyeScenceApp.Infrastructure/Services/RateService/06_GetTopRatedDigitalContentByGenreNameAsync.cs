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
        public async Task<Response<IEnumerable<DigitalContentDTO>>> GetTopRatedDigitalContentByGenreNameAsync(string name)
                            {
                                var topRatedDigitalContents = await _ratingRepository.GetTopRatedDigitalContentsByGenreAsync(name);
                                if (topRatedDigitalContents == null || !topRatedDigitalContents.Any())
                                {
                                    return _responseHandler.NotFound<IEnumerable<DigitalContentDTO>>("No top-rated digital contents found.");
                                }

                                var rateDtos = _mapper.Map<IEnumerable<DigitalContentDTO>>(topRatedDigitalContents);
                                return _responseHandler.Success(rateDtos);
                            }
    }
}
