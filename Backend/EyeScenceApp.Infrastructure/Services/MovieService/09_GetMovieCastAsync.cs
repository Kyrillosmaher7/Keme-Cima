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
        public async Task<Response<IEnumerable<CelebirtyBaseDTO>>?> GetMovieCastAsync(Guid movieId)
                            {
                                var actorDTOs = null as IEnumerable<CelebirtyBaseDTO>;
                                // if (movieId == Guid.Empty)
                                // {
                                //     return _responseHandler.BadRequest<IEnumerable<ActorDTO>>("Movie Id Not Valid");
                                // }
                                // var ExistMovie = await _movieRepository.GetByIdAsync(movieId, false);
                                // if (ExistMovie == null)
                                // {
                                //     return _responseHandler.NotFound<IEnumerable<ActorDTO>>($"Movie with ID {movieId} not found.");
                                // }
                                // var actors = await _castRepository.GetActorsByMovieIdAsync(movieId);
                                // if (actors == null || !actors.Any())
                                // {
                                //     return _responseHandler.NotFound<IEnumerable<ActorDTO>>($"No cast found for movie with ID {movieId}.");
                                // }
                                // var actorDTOs = _mapper.Map<IEnumerable<ActorDTO>>(actors);
                                return _responseHandler.Success(actorDTOs, $"Cast for movie with ID {movieId} retrieved successfully.");
                            }
    }
}
