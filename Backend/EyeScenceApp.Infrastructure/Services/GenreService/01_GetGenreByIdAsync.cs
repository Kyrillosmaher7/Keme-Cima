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
        public async Task<Response<GenreDTO>> GetGenreByIdAsync(int id)
                            {
                                if (id <= 0)
                                    return _responseHandler.BadRequest<GenreDTO>("Genre ID is invalid.");

                                var genre = await _genreRepository.GetByIdAsync(id);
                                if (genre == null)
                                    return _responseHandler.BadRequest<GenreDTO>("Genre does not exist.");

                                var genreDto = _mapper.Map<GenreDTO>(genre);
                                return _responseHandler.Success(genreDto, "Operation completed.");
                            }
    }
}
