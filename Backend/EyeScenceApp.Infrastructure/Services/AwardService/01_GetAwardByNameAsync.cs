using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Awards;
using EyeScenceApp.Application.DTOs.Awards.CelebirtyAwards;
using EyeScenceApp.Application.DTOs.Awards.DigitalContentAwards;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class AwardService : IAwardService
    {
        public async Task<Response<AwardDTO>> GetAwardByNameAsync(string name)
                            {
                                if (name.IsNullOrEmpty())
                                {
                                    return _responseHandler.BadRequest<AwardDTO>("Award name cannot be null or Empty.");
                                }
                                var award = await _awardRepository.GetAwardByNameAsync(name);
                                if (award == null)
                                {
                                    return _responseHandler.NotFound<AwardDTO>($"Award with name '{name}' not found.");
                                }
                                var awardDTO = _mapper.Map<AwardDTO>(award);
                                return _responseHandler.Success<AwardDTO>(awardDTO , "Award Restrived SuccessFully");
                            }
    }
}
