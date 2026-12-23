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
        public async Task<Response<IEnumerable<SeriesDTO>>> GetNewRealseSeriesAsync(int top_k = 20)
                            {
                                var seriesList = await _seriesRepository.GetNewAddedSeriesAsync(top_k);
                                if (seriesList == null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<SeriesDTO>>("No series found with the given title.");
                                }
                                var seriesDTOList = _mapper.Map<IEnumerable<SeriesDTO>>(seriesList);
                                var resultsImages = await _imageRepository.GetImagesByOwnersIds(seriesDTOList.Select(data => data.Id).ToList(), ImageOwnerType.DigitalContent);
                                foreach (var content in seriesDTOList)
                                {
                                    var images = resultsImages.GetValueOrDefault(content.Id)
                                                 ?? Enumerable.Empty<Image>();

                                    content.Images = _mapper.Map<List<ImageDTO>>(images);
                                }
                                return _responseHandler.Success(seriesDTOList);
                            }
    }
}
