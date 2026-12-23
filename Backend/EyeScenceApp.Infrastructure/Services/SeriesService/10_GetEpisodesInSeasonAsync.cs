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
        public async Task<Response<IEnumerable<EpisodeDTO>>> GetEpisodesInSeasonAsync(Guid seriesId, int SeasonNumber)
                            {
                                if (seriesId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<EpisodeDTO>>("Invalid series ID.");
                                }
                                if (SeasonNumber <= 0)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<EpisodeDTO>>("Invalid season number provided.");
                                }
                                var existingSeries = await _seriesRepository.isExists(seriesId);
                                if (!existingSeries)
                                {
                                    return _responseHandler.NotFound<IEnumerable<EpisodeDTO>>("Series not found.");
                                }
                                // Fetching episodes of the series for the specified season
                                var episodes = await _episodeRepository.GetEpsidoesInSeasonOfSeriesAsync(seriesId, SeasonNumber);
                                if (episodes == null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<EpisodeDTO>>("No episodes found for this series in the specified season.");
                                }
                                var episodesDTOs = _mapper.Map<IEnumerable<EpisodeDTO>>(episodes);
                                var resultsImages = await _imageRepository.GetImagesByOwnersIds(episodesDTOs.Select(data => data.Id).ToList(), ImageOwnerType.DigitalContent);
                                foreach (var episode in episodesDTOs)
                                {
                                    var images = resultsImages.GetValueOrDefault(episode.Id)
                                                 ?? Enumerable.Empty<Image>();

                                    episode.Images = _mapper.Map<IEnumerable<ImageDTO>>(images);
                                }
                                return _responseHandler.Success(episodesDTOs);
                            }
    }
}
