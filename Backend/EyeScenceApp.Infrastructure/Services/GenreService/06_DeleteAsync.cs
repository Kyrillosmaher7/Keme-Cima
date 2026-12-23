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
        public async Task<Response<bool>> DeleteAsync(int id)
                            {
                                if (id <= 0)
                                    return _responseHandler.BadRequest<bool>("Genre ID is invalid.");

                                var existingGenre = await _genreRepository.GetByIdAsync(id, true);
                                if (existingGenre == null)
                                    return _responseHandler.BadRequest<bool>("Genre does not exist.");

                                await _genreRepository.DeleteAsync(existingGenre);
                                return _responseHandler.Success(true, "Genre deleted successfully.");
                            }
    }
}
