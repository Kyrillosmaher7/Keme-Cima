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
        public async Task<Response<MovieDTO>> GetMovieAsync(Guid movieId)
                            {
                                if (movieId == Guid.Empty)
                                {
                                    return _responseHandler.BadRequest<MovieDTO>("Movie ID cannot be empty.");
                                }
                                var movie = await _movieRepository.GetByIdAsync(movieId, false);
                                if (movie == null)
                                {
                                    return _responseHandler.NotFound<MovieDTO>($"Movie with ID {movieId} not found.");
                                }
                                var movieDTO = _mapper.Map<MovieDTO>(movie);
                                var Images = await _imageRepository.GetImagesByOwnerId(movieDTO.Id, ImageOwnerType.DigitalContent);
                                movieDTO.Images = _mapper.Map<List<ImageDTO>>(Images);
                                return _responseHandler.Success(movieDTO);
                            }
    }
}
