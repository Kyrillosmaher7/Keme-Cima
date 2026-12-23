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
        public async Task<Response<EpisodeDTO>> UpdateEpisodeAsync(UpdateEpisodeDTO updateEpisodeDTO)
                            {
                                if (updateEpisodeDTO is null)
                                {
                                    return _responseHandler.BadRequest<EpisodeDTO>("Updated Episode DTO cannot be null.");
                                }

                                var episode = await _episodeRepository.GetByIdAsync(updateEpisodeDTO.Id, true);
                                if (episode == null)
                                {
                                    return _responseHandler.NotFound<EpisodeDTO>("Episode not found.");
                                }
                                // check if  new series Id Exist In Case it changed
                                var series = await _seriesRepository.GetByIdAsync(updateEpisodeDTO.SeriesId, false);
                                if (series == null)
                                {
                                    return _responseHandler.NotFound<EpisodeDTO>("Series not found.");
                                }
                                _mapper.Map(updateEpisodeDTO, episode);

                                try
                                {
                                    await using var transaction = await _episodeRepository.BeginTransactionAsync();

                                    if (updateEpisodeDTO.Poster != null)
                                    {
                                        // var oldImage = await _imageRepository.GetByIdAsync((Guid)episode.ImageId, true);
                                        // if (oldImage != null)
                                        // {
                                        //     var result = await _imageUploaderService.DeleteImageByUrlAsync(oldImage.Url);
                                        //     if (!result)
                                        //     {
                                        //         await transaction.RollbackAsync();
                                        //         return _responseHandler.BadRequest<EpisodeDTO>(null, "Failed to delete old poster.");
                                        //     }

                                        //     await _imageRepository.DeleteAsync(oldImage);
                                        // }

                                        var posterResult = await _imageUploaderService.UploadImageAsync(
                                            updateEpisodeDTO.Poster,
                                            ImageFolder.DigitalContentsImages);

                                        if (posterResult.Error is not null)
                                        {
                                            await transaction.RollbackAsync();
                                            return _responseHandler.BadRequest<EpisodeDTO>(null, "Failed to upload new poster.");
                                        }

                                        var newPoster = new Image
                                        {
                                            IsPrimary = true,
                                            Url = posterResult.Url.ToString()
                                        };

                                        var createdPoster = await _imageRepository.AddAsync(newPoster);
                                        if (createdPoster == null)
                                        {
                                            return _responseHandler.Failed<EpisodeDTO>("Failed to save new poster.");
                                        }

                                       // episode.ImageId = createdPoster.Id;
                                    }

                                    await _episodeRepository.UpdateAsync(episode);
                                    await _episodeRepository.CommitAsync();

                                    var updatedEpisode = await _episodeRepository.GetByIdAsync(episode.Id, false);
                                    return _responseHandler.Success(_mapper.Map<EpisodeDTO>(updatedEpisode), "Episode updated successfully.");
                                }
                                catch (Exception ex)
                                {
                                    await _episodeRepository.RollBackAsync();
                                    return _responseHandler.Failed<EpisodeDTO>($"An error occurred while updating the episode: {ex.Message}");
                                }
                            }
    }
}
