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
        public async Task<Response<bool>> DeleteSeriesAsync(Guid seriesId)
                            {
                                if (seriesId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Invalid episode ID.");
                                }
                                var existingSeries = await _seriesRepository.GetByIdAsync(seriesId, false);
                                if (existingSeries == null)
                                {
                                    return _responseHandler.NotFound<bool>("Series not found.");
                                }
                                // Delete the episode
                                var image = await _imageRepository.GetByIdAsync((Guid)existingSeries.PosterId, false);
                                if (image != null)
                                {
                                    var deleteResult = await _imageUploaderService.DeleteImageByUrlAsync(image.Url);
                                    if (!deleteResult)
                                    {
                                        return _responseHandler.Failed<bool>("Failed to delete Series poster image.");
                                    }
                                    else
                                    {
                                        await _imageRepository.DeleteAsync(image);
                                        await _seriesRepository.DeleteAsync(existingSeries);
                                        return _responseHandler.Success(true, "Series deleted successfully.");
                                    }
                                }
                                else
                                {
                                    await _seriesRepository.DeleteAsync(existingSeries);
                                    return _responseHandler.Success(true, "Series deleted successfully ,No poster Found to deleted.");
                                }
                            }
    }
}
