using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Genres;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class GenreService : IGenreService
    {
        public async Task<Response<GenreDTO>> GetGenreByNameAsync(string name)
                            {
                                if (name.IsNullOrEmpty())
                                    return _responseHandler.BadRequest<GenreDTO>("Genre name is invalid.");

                                var genre = await _genreRepository.GetByNameAsync(name);
                                if (genre == null)
                                    return _responseHandler.BadRequest<GenreDTO>("Genre does not exist.");

                                var genreDto = _mapper.Map<GenreDTO>(genre);
                                return _responseHandler.Success(genreDto, "Operation completed.");
                            }
    }
}
