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
        public async Task<Response<bool>> DeleteEpisodeAsync(Guid episodeId)
                            {
                                if (episodeId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Invalid episode ID.");
                                }
                                var existingEpisode = await _episodeRepository.GetByIdAsync(episodeId, false);
                                if (existingEpisode == null)
                                {
                                    return _responseHandler.NotFound<bool>("Episode not found.");
                                }
                                // Delete the episode
                                var images = await _imageRepository.GetImagesByOwnerId(episodeId,ImageOwnerType.DigitalContent);
                                if (images != null)
                                {
                                    foreach (var image in images)
                                    {
                                       var deleteResult = await _imageUploaderService.DeleteImageByUrlAsync(image.Url);
                                        if (!deleteResult)
                                        {
                                            return _responseHandler.Failed<bool>("Failed to delete Episode poster image.");
                                        }

                                        await _imageRepository.DeleteAsync(image);
                                    }


                                        await _episodeRepository.DeleteAsync(existingEpisode);
                                        return _responseHandler.Success(true, "Episode deleted successfully.");
                                }
                                else
                                {
                                    await _episodeRepository.DeleteAsync(existingEpisode);
                                    return _responseHandler.Success(true, "Episode deleted successfully ,No poster Found to deleted.");
                                }
                            }
    }
}
