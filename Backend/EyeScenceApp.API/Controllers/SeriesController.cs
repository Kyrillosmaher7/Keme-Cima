
using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.DTOs.EpisodeDTO;
using EyeScenceApp.Application.DTOs.Series;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides endpoints for retrieving and managing series and their episodes.
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    public class SeriesController : ControllerBase
    {
        private readonly ISeriesService _seriesService;

        public SeriesController(ISeriesService seriesService)
        {
            _seriesService = seriesService;
        }

        // =========================================================
        // SERIES - GET
        // =========================================================

        /// <summary>
        /// Retrieves all series.
        /// </summary>
        [HttpGet(Router.Series.GetAll)]
        [SwaggerOperation(
            Summary = "Get all series",
            Description = "Retrieves the complete collection of series.")]
        [ProducesResponseType(typeof(PaginatedResult<SeriesDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(int PageNumber = 1, int pageSize = 20)
        {
            var response = await _seriesService.GetAllSeriesAsync(PageNumber, pageSize);

            return Router.FinalResponse<PaginatedResult<SeriesDTO>>(response);
        }

        /// <summary>
        /// Retrieves a series by its unique identifier.
        /// </summary>
        /// <param name="Id">The series identifier.</param>
        [HttpGet(Router.Series.GetById)]
        [SwaggerOperation(
            Summary = "Get series by ID",
            Description = "Retrieves the details of a specific series.")]
        [ProducesResponseType(typeof(SeriesDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] Guid Id)
        {
            var response = await _seriesService.GetSeriesByIdAsync(Id);

            return Router.FinalResponse<SeriesDTO>(response);
        }

        /// <summary>
        /// Searches for series by title.
        /// </summary>
        /// <param name="title">The title of the series.</param>
        [HttpGet(Router.Series.GetByTitle)]
        [SwaggerOperation(
            Summary = "Search series by title",
            Description = "Retrieves series matching the supplied title.")]
        [ProducesResponseType(typeof(IEnumerable<SeriesDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByTitle([FromRoute] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest("Title cannot be empty.");

            var response = await _seriesService.SearchSeriesByTiltle(title.Trim());

            return Router.FinalResponse<IEnumerable<SeriesDTO>>(response);
        }

        /// <summary>
        /// Retrieves all episodes belonging to a series.
        /// </summary>
        /// <param name="Id">The series identifier.</param>
        [HttpGet(Router.Series.GetSeriesEpisodes)]
        [SwaggerOperation(
            Summary = "Get series episodes",
            Description = "Retrieves all episodes belonging to a specific series.")]
        [ProducesResponseType(typeof(IEnumerable<EpisodeDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEpisodes([FromRoute] Guid Id)
        {
            var response = await _seriesService.GetSeriesEpisodesAsync(Id);

            return Router.FinalResponse<IEnumerable<EpisodeDTO>>(response);
        }

        /// <summary>
        /// Retrieves episodes from a specific season of a series.
        /// </summary>
        /// <param name="Id">The series identifier.</param>
        /// <param name="seasonNum">The season number.</param>
        [HttpGet(Router.Series.GetSeriesEpisodesInSeason)]
        [SwaggerOperation(
            Summary = "Get episodes by season",
            Description = "Retrieves episodes belonging to a specific season of a series.")]
        [ProducesResponseType(typeof(IEnumerable<EpisodeDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetEpisodesInSeason(
            [FromRoute] Guid Id,
            [FromRoute] int seasonNum)
        {
            if (seasonNum < 1)
                return BadRequest("Season number must be greater than zero.");

            var response = await _seriesService.GetEpisodesInSeasonAsync(Id, seasonNum);

            return Router.FinalResponse<IEnumerable<EpisodeDTO>>(response);
        }

        /// <summary>
        /// Retrieves the highest-rated series.
        /// </summary>
        [HttpGet(Router.Series.GetTopRated)]
        [SwaggerOperation(
            Summary = "Get top-rated series",
            Description = "Retrieves series ranked by their ratings.")]
        [ProducesResponseType(typeof(IEnumerable<SeriesDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTopRated([FromQuery]int top_k= 20)
        {
            var response = await _seriesService.GetTopRatedSeriesAsync(top_k);

            return Router.FinalResponse<IEnumerable<SeriesDTO>>(response);
        }

        /// <summary>
        /// Retrieves newly released series.
        /// </summary>
        [HttpGet(Router.Series.GetNewRealse)]
        [SwaggerOperation(
            Summary = "Get new releases",
            Description = "Retrieves recently released series.")]
        [ProducesResponseType(typeof(IEnumerable<SeriesDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetNewlyAdded([FromQuery] int top_k = 20)
        {
            var response = await _seriesService.GetNewRealseSeriesAsync(top_k);

            return Router.FinalResponse<IEnumerable<SeriesDTO>>(response);
        }

        /// <summary>
        /// Retrieves series belonging to a specific genre.
        /// </summary>
        /// <param name="genreId">The genre identifier.</param>
        [HttpGet(Router.Series.GetSeriesByGenre)]
        [SwaggerOperation(
            Summary = "Get series by genre",
            Description = "Retrieves all series associated with a specific genre.")]
        [ProducesResponseType(typeof(IEnumerable<SeriesDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSeriesInGenre([FromRoute] byte genreId)
        {
            var response = await _seriesService.GetAllSeriesByGenreAsync(genreId);

            return Router.FinalResponse<IEnumerable<SeriesDTO>>(response);
        }

        // =========================================================
        // SERIES - POST
        // =========================================================

        /// <summary>
        /// Creates a new series.
        /// </summary>
        /// <param name="dto">The series information and uploaded files.</param>
        [HttpPost(Router.Series.CreateSeries)]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(
            Summary = "Create a series",
            Description = "Creates a new series using form data.")]
        [ProducesResponseType(typeof(SeriesDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSeries([FromForm] CreateSeriesDTO dto)
        {
            var response = await _seriesService.CreateSeriesAsync(dto);

            return Router.FinalResponse<SeriesDTO>(response);
        }

        /// <summary>
        /// Adds an episode to a series.
        /// </summary>
        /// <param name="dto">The episode information and uploaded files.</param>
        [HttpPost(Router.Series.AddEpisode)]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(
            Summary = "Create an episode",
            Description = "Creates an episode and associates it with a series.")]
        [ProducesResponseType(typeof(EpisodeDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateEpisode([FromForm] CreateEpisodeDTO dto)
        {
            var response = await _seriesService.CreateEpisodeAsync(dto);

            return Router.FinalResponse<EpisodeDTO>(response);
        }

        // =========================================================
        // SERIES - PUT
        // =========================================================

        /// <summary>
        /// Updates an existing series.
        /// </summary>
        /// <param name="dto">The updated series information.</param>
        [HttpPut(Router.Series.UpdateSeries)]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(
            Summary = "Update a series",
            Description = "Updates an existing series.")]
        [ProducesResponseType(typeof(SeriesDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSeries([FromForm] UpdateSeriesDTO dto)
        {
            var response = await _seriesService.UpdateSeriesAsync(dto);

            return Router.FinalResponse<SeriesDTO>(response);
        }

        /// <summary>
        /// Updates an existing episode.
        /// </summary>
        /// <param name="dto">The updated episode information.</param>
        [HttpPut(Router.Series.UpdateEpisode)]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(
            Summary = "Update an episode",
            Description = "Updates an existing episode.")]
        [ProducesResponseType(typeof(EpisodeDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateEpisode([FromForm] UpdateEpisodeDTO dto)
        {
            var response = await _seriesService.UpdateEpisodeAsync(dto);

            return Router.FinalResponse<EpisodeDTO>(response);
        }

        // =========================================================
        // SERIES - DELETE
        // =========================================================

        /// <summary>
        /// Deletes a series.
        /// </summary>
        /// <param name="Id">The series identifier.</param>
        [HttpDelete(Router.Series.DeleteSeries)]
        [SwaggerOperation(
            Summary = "Delete a series",
            Description = "Deletes a series using its unique identifier.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSeries([FromRoute] Guid Id)
        {
            var response = await _seriesService.DeleteSeriesAsync(Id);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Deletes an episode.
        /// </summary>
        /// <param name="Id">The episode identifier.</param>
        [HttpDelete(Router.Series.DeleteEpisode)]
        [SwaggerOperation(
            Summary = "Delete an episode",
            Description = "Deletes an episode using its unique identifier.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEpisode([FromRoute] Guid Id)
        {
            var response = await _seriesService.DeleteEpisodeAsync(Id);

            return Router.FinalResponse<bool>(response);
        }
    }
}
