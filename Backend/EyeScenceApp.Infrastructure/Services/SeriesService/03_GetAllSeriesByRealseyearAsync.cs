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
        public async Task<Response<IEnumerable<SeriesDTO>>> GetAllSeriesByRealseyearAsync(int year)
                            {
                                if (year <= 0)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<SeriesDTO>>("Invalid release year provided.");

                                }
                                Expression<Func<Series, bool>> searchPredicate = sd => sd.ReleaseYear == year;

                                Expression<Func<Series, double>> orderBy = sd => sd.Rate; // default ordering

                                bool ascending = false;
                                var seriesList = await _seriesRepository.FilterListAsync(orderBy, searchPredicate, ascending);
                                if (seriesList == null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<SeriesDTO>>("No series found for the given release year.");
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
