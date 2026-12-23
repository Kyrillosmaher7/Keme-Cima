using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.DTOs.Movies;
using EyeScenceApp.Application.DTOs.SingleDocumentries;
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
    public partial class MovieService : IMovieService
    {
        public async Task<Response<MovieDTO>> UpdateMovieAsync(UpdateMovieDTO updateMovieDTO)
                            {
                                if (updateMovieDTO is null)
                                {
                                    return _responseHandler.BadRequest<MovieDTO>(" Updated Movie DTO can not be null");

                                }

                                var movie = await _movieRepository.GetByIdAsync(updateMovieDTO.Id, true);
                                if (movie == null)
                                {
                                    return _responseHandler.NotFound<MovieDTO>("movie not found.");
                                }
                                _mapper.Map(updateMovieDTO, movie);
                                try
                                {
                                    // Begin transaction
                                    await using var transaction = await _movieRepository.BeginTransactionAsync();
                                    if (updateMovieDTO.Poster is not null)
                                    {
                                        // If a new poster is provided, delete the old one if it exists
                                        var deleteImage = await _imageRepository.GetByIdAsync(movie.Id, true);
                                        if (deleteImage != null)
                                        {
                                            var result = await _imageUploaderService.DeleteImageByUrlAsync(deleteImage.Url);
                                            if (!result)
                                            {
                                                await transaction.RollbackAsync();
                                                return _responseHandler.BadRequest<MovieDTO>(null, "Failed to delete old Poster.");
                                            }
                                            await _imageRepository.DeleteAsync(deleteImage);
                                        }
                                        // Upload primary image
                                        var PosterResult = await _imageUploaderService.UploadImageAsync(
                                            updateMovieDTO.Poster,
                                            ImageFolder.DigitalContentsImages);

                                        if (PosterResult.Error is not null)
                                        {
                                            await transaction.RollbackAsync();
                                            return _responseHandler.BadRequest<MovieDTO>(null, "Failed to upload primary Poster.");
                                        }
                                        // Create image record
                                        var Poster = new Image
                                        {
                                            IsPrimary = true,
                                            Url = PosterResult.Url.ToString()
                                        };
                                        var createdPoster = await _imageRepository.AddAsync(Poster);

                                        if (createdPoster == null)
                                        {
                                            return _responseHandler.Failed<MovieDTO>("Failed to Save movie poster.");
                                        }
                                        movie.PosterId = createdPoster.Id;

                                    }


                                    await _movieRepository.UpdateAsync(movie);

                                    await _movieRepository.CommitAsync();
                                    var createdMovie = await _movieRepository.GetByIdAsync(movie.Id, false);
                                    return _responseHandler.Success(_mapper.Map<MovieDTO>(createdMovie), "Movie created successfully.");

                                }
                                catch (Exception ex)
                                {
                                    // Handle exceptions and rollback transaction
                                    await _movieRepository.RollBackAsync();
                                    return _responseHandler.Failed<MovieDTO>($"An error occurred while creating the Movie: {ex.Message}");
                                }
                            }
    }
}
