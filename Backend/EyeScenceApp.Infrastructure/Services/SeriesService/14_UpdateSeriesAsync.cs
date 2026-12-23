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
        public async Task<Response<SeriesDTO>> UpdateSeriesAsync(UpdateSeriesDTO updateSeriesDTO)
                            {
                                if (updateSeriesDTO is null)
                                {
                                    return _responseHandler.BadRequest<SeriesDTO>("Updated Series DTO cannot be null.");
                                }

                                var series = await _seriesRepository.GetByIdAsync(updateSeriesDTO.Id, true);
                                if (series == null)
                                {
                                    return _responseHandler.NotFound<SeriesDTO>("Series not found.");
                                }

                                _mapper.Map(updateSeriesDTO, series);

                                try
                                {
                                    await using var transaction = await _seriesRepository.BeginTransactionAsync();

                                    if (updateSeriesDTO.Poster != null)
                                    {
                                        var oldImage = await _imageRepository.GetByIdAsync((Guid)series.PosterId, true);
                                        if (oldImage != null)
                                        {
                                            var result = await _imageUploaderService.DeleteImageByUrlAsync(oldImage.Url);
                                            if (!result)
                                            {
                                                await transaction.RollbackAsync();
                                                return _responseHandler.BadRequest<SeriesDTO>(null, "Failed to delete old poster.");
                                            }

                                            await _imageRepository.DeleteAsync(oldImage);
                                        }

                                        var posterResult = await _imageUploaderService.UploadImageAsync(
                                            updateSeriesDTO.Poster,
                                            ImageFolder.DigitalContentsImages);

                                        if (posterResult.Error is not null)
                                        {
                                            await transaction.RollbackAsync();
                                            return _responseHandler.BadRequest<SeriesDTO>(null, "Failed to upload new poster.");
                                        }

                                        var newPoster = new Image
                                        {
                                            IsPrimary = true,
                                            Url = posterResult.Url.ToString()
                                        };

                                        var createdPoster = await _imageRepository.AddAsync(newPoster);
                                        if (createdPoster == null)
                                        {
                                            return _responseHandler.Failed<SeriesDTO>("Failed to save new poster.");
                                        }

                                        series.PosterId = createdPoster.Id;
                                    }

                                    await _seriesRepository.UpdateAsync(series);
                                    await _seriesRepository.CommitAsync();

                                    var updatedSeries = await _seriesRepository.GetByIdAsync(series.Id, false);
                                    return _responseHandler.Success(_mapper.Map<SeriesDTO>(updatedSeries), "Series updated successfully.");
                                }
                                catch (Exception ex)
                                {
                                    await _seriesRepository.RollBackAsync();
                                    return _responseHandler.Failed<SeriesDTO>($"An error occurred while updating the Series: {ex.Message}");
                                }
                            }
    }
}
