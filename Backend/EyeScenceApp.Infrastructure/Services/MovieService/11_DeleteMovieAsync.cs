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
        public async Task<Response<bool>> DeleteMovieAsync(Guid movieId)
                            {
                                if (movieId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<bool>("Movie ID cannot be empty.");
                                }
                                var movie = await _movieRepository.GetByIdAsync(movieId, false);
                                if (movie == null)
                                {
                                    return _responseHandler.NotFound<bool>($"Movie with ID {movieId} not found.");
                                }
                                var image = await _imageRepository.GetByIdAsync((Guid)movie.PosterId, false);
                                if (image != null)
                                {
                                    var deleteResult = await _imageUploaderService.DeleteImageByUrlAsync(image.Url);
                                    if (!deleteResult)
                                    {
                                        return _responseHandler.Failed<bool>("Failed to delete movie poster image.");
                                    }
                                    else
                                    {
                                        await _imageRepository.DeleteAsync(image);
                                        await _movieRepository.DeleteAsync(movie);
                                        return _responseHandler.Success(true, "Movie deleted successfully.");
                                    }
                                }
                                else
                                {
                                    await _movieRepository.DeleteAsync(movie);
                                    return _responseHandler.Success(true, "Movie deleted successfully ,No poster Found to deleted.");
                                }

                            }
    }
}
