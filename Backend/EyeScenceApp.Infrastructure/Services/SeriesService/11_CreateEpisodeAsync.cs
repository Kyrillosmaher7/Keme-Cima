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
        public async Task<Response<EpisodeDTO>> CreateEpisodeAsync(CreateEpisodeDTO createEpisodeDTO)
                            {
                                if (createEpisodeDTO is null)
                                {
                                    return _responseHandler.BadRequest<EpisodeDTO>("Create Episode DTO cannot be null.");
                                }
                                var series = await _seriesRepository.GetByIdAsync(createEpisodeDTO.SeriesId, false);
                                if (series == null)
                                {
                                    return _responseHandler.NotFound<EpisodeDTO>("Series not found.");
                                }
                                try
                                {
                                    var episode = _mapper.Map<Episode>(createEpisodeDTO);

                                    await using var transaction = await _episodeRepository.BeginTransactionAsync();

                                    try
                                    {
                                        var posterResult = await _imageUploaderService.UploadImageAsync(
                                            createEpisodeDTO.Poster,
                                            ImageFolder.DigitalContentsImages);

                                        if (posterResult.Error is not null)
                                        {
                                            await transaction.RollbackAsync();
                                            return _responseHandler.BadRequest<EpisodeDTO>(null, "Failed to upload poster.");
                                        }

                                        var poster = new Image
                                        {
                                            IsPrimary = true,
                                            Url = posterResult.Url.ToString()
                                        };

                                        var createdPoster = await _imageRepository.AddAsync(poster);
                                        if (createdPoster == null)
                                        {
                                            return _responseHandler.Failed<EpisodeDTO>("Failed to save episode poster.");
                                        }

                                        //episode.ImageId = createdPoster.Id;

                                        var createdEpisode = await _episodeRepository.AddAsync(episode);
                                        if (createdEpisode == null)
                                        {
                                            return _responseHandler.Failed<EpisodeDTO>("Failed to create episode.");
                                        }

                                        await _episodeRepository.CommitAsync();
                                        return _responseHandler.Created(_mapper.Map<EpisodeDTO>(createdEpisode), "Episode created successfully.");
                                    }
                                    catch (Exception ex)
                                    {
                                        await _episodeRepository.RollBackAsync();
                                        return _responseHandler.Failed<EpisodeDTO>($"An error occurred while creating the episode: {ex.Message}");
                                    }
                                }
                                catch
                                {
                                    return _responseHandler.BadRequest<EpisodeDTO>(null, "An error occurred while starting the transaction.");
                                }
                            }
    }
}
