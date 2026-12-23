using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.EpisodeDTO;
using EyeScenceApp.Application.DTOs.Series;
using EyeScenceApp.Application.DTOs.Series;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.IServices
{
    public interface ISeriesService
    {
        public Task<Response<SeriesDTO>> GetSeriesByIdAsync(Guid seriesId);
        public Task<Response<IEnumerable<SeriesDTO>>> SearchSeriesByTiltle(string title);
        public Task<Response<PaginatedResult<SeriesDTO>>> GetAllSeriesAsync(int pageNumber = 1, int pageSize = 20);
        public Task<Response<IEnumerable<SeriesDTO>>> GetAllSeriesByCountryAsync(Nationality countryName);
        public Task<Response<IEnumerable<SeriesDTO>>> GetAllSeriesByRealseyearAsync(int year);
        public Task<Response<IEnumerable<SeriesDTO>>> GetAllSeriesByGenreAsync(int genreId);
        public Task<Response<IEnumerable<SeriesDTO>>> GetTopRatedSeriesAsync(int top_k);
        public Task<Response<IEnumerable<SeriesDTO>>> GetNewRealseSeriesAsync(int top_k);
        public Task<Response<IEnumerable<EpisodeDTO>>> GetSeriesEpisodesAsync(Guid seriesId);
        public Task<Response<IEnumerable<EpisodeDTO>>> GetEpisodesInSeasonAsync(Guid seriesId, int SeasonNumber);
        public Task<Response<SeriesDTO>> CreateSeriesAsync(CreateSeriesDTO createSeriesDTO);
        public Task<Response<EpisodeDTO>> CreateEpisodeAsync(CreateEpisodeDTO createEpisodeDTO);
        public Task<Response<SeriesDTO>> UpdateSeriesAsync(UpdateSeriesDTO updateSeriesDTO);
        public Task<Response<EpisodeDTO>> UpdateEpisodeAsync(UpdateEpisodeDTO updateEpisodeDTO);
        public Task<Response<bool>> DeleteSeriesAsync(Guid seriesId);
        public Task<Response<bool>> DeleteEpisodeAsync(Guid episodeId);


    }
}
