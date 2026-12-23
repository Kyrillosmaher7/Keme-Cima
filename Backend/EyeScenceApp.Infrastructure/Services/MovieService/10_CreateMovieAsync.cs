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
        public async Task<Response<MovieDTO>> CreateMovieAsync(CreateMovieDTO createMovieDTO)
                            {
                                if (createMovieDTO is null)
                                {
                                    return _responseHandler.BadRequest<MovieDTO>("Create Movie DTO can not be null");

                                }
                                try
                                {
                                    var movie = _mapper.Map<Movie>(createMovieDTO);
                                    // Begin transaction
                                    await using var transaction = await _movieRepository.BeginTransactionAsync();

                                    try
                                    {
                                        // Upload primary image
                                        var PosterResult = await _imageUploaderService.UploadImageAsync(
                                        createMovieDTO.Poster,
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
                                            return _responseHandler.Failed<MovieDTO>("Failed to Save Movie poster.");
                                        }
                                        movie.PosterId = createdPoster.Id;
                                        var createdMovie = await _movieRepository.AddAsync(movie);

                                        if (createdMovie == null)
                                        {
                                            return _responseHandler.Failed<MovieDTO>("Failed to create Movie.");
                                        }

                                        await _movieRepository.CommitAsync();
                                        return _responseHandler.Created(_mapper.Map<MovieDTO>(createdMovie), "Movie created successfully.");

                                    }
                                    catch (Exception ex)
                                    {
                                        // Handle exceptions and rollback transaction
                                        await _movieRepository.RollBackAsync();
                                        return _responseHandler.Failed<MovieDTO>($"An error occurred while creating the Movie: {ex.Message}");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    return _responseHandler.BadRequest<MovieDTO>(null, "An error occurred while starting the transaction.");
                                }
                            }
    }
}
