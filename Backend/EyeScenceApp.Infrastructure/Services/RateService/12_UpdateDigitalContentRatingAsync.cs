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
        private async Task UpdateDigitalContentRatingAsync(Guid digitalContentId)
                            {
                                var digitalContent = await _digitalContentRepository.GetByIdAsync(digitalContentId, true);

                                if (digitalContent == null)
                                    return;

                                var rates = await _ratingRepository.GetAllRatesOfDigitalContentAsync(digitalContentId);

                                digitalContent.RatesCount = rates.Count();

                                digitalContent.Rate = digitalContent.RatesCount == 0
                                    ? 0
                                    : rates.Average(r => r.Value);

                                await _digitalContentRepository.UpdateAsync(digitalContent);
                            }
    }
}
