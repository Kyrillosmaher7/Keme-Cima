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
        public async Task<Response<IEnumerable<GenreDTO>>> GetAllAsync()
                            {
                                var genres = await _genreRepository.GetAllAsync();
                                var genreDtos = _mapper.Map<IEnumerable<GenreDTO>>(genres);
                                return _responseHandler.Success(genreDtos, "Operation completed.");
                            }
    }
}
