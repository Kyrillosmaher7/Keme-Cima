using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Rates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.IServices
{
    public interface IRateService
    {
        public Task<Response<RateDTO>> GetRateByIdAsync(Guid rateId);
        public Task<Response<IEnumerable<RateDTO>>> GetAllUserRatesAsync(string userId);
        public Task<Response<IEnumerable<RateDTO>>> GetRatesByUseridAsync(string userId);
        public Task<Response<IEnumerable<RateDTO>>> GetAllRatesOfDigitalContentAsync(Guid DigitalContentId);
        public Task<Response<IEnumerable<DigitalContentDTO>>> GetTopRatedDigitalContentAsync();
        public Task<Response<IEnumerable<DigitalContentDTO>>> GetTopRatedDigitalContentByGenreNameAsync(string name);
        public Task<Response<RateDTO>> CreateRateAsync(CreateRateDTO rateDto);
        public Task<Response<RateDTO>> UpdateRateAsync(UpdateRateDTO rateDto, string UserId);
        public Task<Response<bool>> DeleteRateAsync(Guid rateId, string UserId);
        public Task<Response<Guid>> IncreamentRateLikeAsync(LikeRateDto dto);
        public Task<Response<bool>> DecreamentRateLikeAsync(Guid rateId, string userId);

    }
}
