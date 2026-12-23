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
        public async Task<Response<SeriesDTO>> CreateSeriesAsync(CreateSeriesDTO createSeriesDTO)
                            {
                                if (createSeriesDTO is null)
                                {
                                    return _responseHandler.BadRequest<SeriesDTO>("Create Series DTO cannot be null.");
                                }

                                try
                                {


                                    await using var transaction = await _seriesRepository.BeginTransactionAsync();

                                    try
                                    {
                                        var posterResult = await _imageUploaderService.UploadImageAsync(
                                            createSeriesDTO.Poster,
                                            ImageFolder.DigitalContentsImages);

                                        if (posterResult.Error is not null)
                                        {
                                            await transaction.RollbackAsync();
                                            return _responseHandler.BadRequest<SeriesDTO>(null, "Failed to upload primary Poster.");
                                        }

                                        var poster = new Image
                                        {
                                            IsPrimary = true,
                                            Url = posterResult.Url.ToString()
                                        };

                                        var createdPoster = await _imageRepository.AddAsync(poster);
                                        if (createdPoster == null)
                                        {
                                            return _responseHandler.Failed<SeriesDTO>("Failed to save series poster.");
                                        }
                                        var series = _mapper.Map<Series>(createSeriesDTO);
                                        series.PosterId = createdPoster.Id;

                                        var createdSeries = await _seriesRepository.AddAsync(series);
                                        if (createdSeries == null)
                                        {
                                            return _responseHandler.Failed<SeriesDTO>("Failed to create series.");
                                        }

                                        await _seriesRepository.CommitAsync();
                                        return _responseHandler.Created(_mapper.Map<SeriesDTO>(createdSeries), "Series created successfully.");
                                    }
                                    catch (Exception ex)
                                    {
                                        await _seriesRepository.RollBackAsync();
                                        return _responseHandler.Failed<SeriesDTO>($"An error occurred while creating the Series: {ex.Message}");
                                    }
                                }
                                catch
                                {
                                    return _responseHandler.BadRequest<SeriesDTO>(null, "An error occurred while starting the transaction.");
                                }
                            }
    }
}
