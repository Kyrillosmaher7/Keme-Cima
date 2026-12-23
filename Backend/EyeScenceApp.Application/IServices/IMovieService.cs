using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.Movies;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.IServices
{
    public interface IMovieService
    {
        public Task<Response<MovieDTO>> GetMovieAsync(Guid movieId);
        public Task<Response<IEnumerable<MovieDTO>>> SearchMoviesByTiltle(string title);
        public Task<Response<PaginatedResult<MovieDTO>>> GetAllMoviesAsync(int pageNumber = 1, int pageSize = 20);
        public Task<Response<IEnumerable<MovieDTO>>> GetAllMoviesByCountryAsync(Nationality countryName);
        public Task<Response<IEnumerable<MovieDTO>>> GetAllMoviesByRealseyearAsync(int year);
        public Task<Response<IEnumerable<MovieDTO>>> GetTopRatedMoviesAsync(int top_k);
        public Task<Response<IEnumerable<MovieDTO>>> GetNewRealseMoviesAsync(int top_k = 20);
        public Task<Response<IEnumerable<MovieDTO>>> GetTopMoviesByRevenuesAsync(int top_k);
        public Task<Response<IEnumerable<CelebirtyBaseDTO>?>> GetMovieCastAsync(Guid movieId);
        public Task<Response<MovieDTO>> CreateMovieAsync(CreateMovieDTO createMovieDTO);
        public Task<Response<MovieDTO>> UpdateMovieAsync(UpdateMovieDTO updateDocumantaryDTO);
        public Task<Response<bool>> DeleteMovieAsync(Guid documantryId);

    }
}


