using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.EpisodeDTO;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.DTOs.Series;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class SeriesService : ISeriesService
    {
        public async Task<Response<SeriesDTO>> GetSeriesByIdAsync(Guid seriesId)
                            {
                                if (seriesId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<SeriesDTO>("Invalid series ID.");
                                }
                                var series = await _seriesRepository.GetByIdAsync(seriesId, false);
                                if (series == null)
                                {
                                    return _responseHandler.NotFound<SeriesDTO>("Series not found.");
                                }
                                var seriesDTO = _mapper.Map<SeriesDTO>(series);
                                var Images = await _imageRepository.GetImagesByOwnerId(seriesDTO.Id, ImageOwnerType.DigitalContent);
                                seriesDTO.Images = _mapper.Map<List<ImageDTO>>(Images);
                                return _responseHandler.Success(seriesDTO);
                            }
    }
}
