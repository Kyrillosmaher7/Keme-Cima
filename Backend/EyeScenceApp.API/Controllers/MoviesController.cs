
using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.DTOs.Movies;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides endpoints for retrieving and managing movies.
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        // =========================================================
        // GET
        // =========================================================

        /// <summary>
        /// Retrieves all movies.
        /// </summary>
        [HttpGet(Router.Movies.GetAll)]
        [SwaggerOperation(
            Summary = "Get all movies",
            Description = "Retrieves the complete collection of movies.")]
        [ProducesResponseType(typeof(PaginatedResult<MovieDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllMoviesAsync(int pageNumber = 1, int pageSize = 20)
        {
            var response = await _movieService.GetAllMoviesAsync(pageNumber, pageSize);

            return Router.FinalResponse<PaginatedResult<MovieDTO>>(response);
        }

        /// <summary>
        /// Retrieves a movie by its unique identifier.
        /// </summary>
        /// <param name="Id">The movie identifier.</param>
        [HttpGet(Router.Movies.GetMovieById)]
        [SwaggerOperation(
            Summary = "Get movie by ID",
            Description = "Retrieves the details of a specific movie.")]
        [ProducesResponseType(typeof(MovieDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSingleMovieAsync([FromRoute] Guid Id)
        {
            var response = await _movieService.GetMovieAsync(Id);

            return Router.FinalResponse<MovieDTO>(response);
        }

        /// <summary>
        /// Retrieves the cast members of a movie.
        /// </summary>
        /// <param name="Id">The movie identifier.</param>
        // [HttpGet(Router.Movies.GetMovieCast)]
        // [SwaggerOperation(
        //     Summary = "Get movie cast",
        //     Description = "Retrieves the actors associated with a specific movie.")]
        // [ProducesResponseType(typeof(IEnumerable<ActorDTO>), StatusCodes.Status200OK)]
        // public async Task<IActionResult> GetMovieCastAsync([FromRoute] Guid Id)
        // {
        //     var response = await _movieService.GetMovieCastAsync(Id);

        //     return Router.FinalResponse<IEnumerable<ActorDTO>>(response);
        // }

        /// <summary>
        /// Searches movies by title.
        /// </summary>
        /// <param name="searchTerm">The title or part of the title to search for.</param>
        [HttpGet(Router.Movies.SearchMovies)]
        [SwaggerOperation(
            Summary = "Search movies by title",
            Description = "Returns movies whose titles match the supplied search term.")]
        [ProducesResponseType(typeof(IEnumerable<MovieDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SearchMoviesAsync(
            [FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest("Search term cannot be empty.");

            var response = await _movieService.SearchMoviesByTiltle(searchTerm.Trim());

            return Router.FinalResponse<IEnumerable<MovieDTO>>(response);
        }

        /// <summary>
        /// Retrieves movies produced in a specific country.
        /// </summary>
        /// <param name="country">The country nationality value.</param>
        [HttpGet(Router.Movies.SearchMoviesByCountry)]
        [SwaggerOperation(
            Summary = "Get movies by country",
            Description = "Retrieves movies filtered by their country of origin.")]
        [ProducesResponseType(typeof(IEnumerable<MovieDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SearchMoviesByCountryAsync(
            [FromQuery] Nationality country)
        {
            if (!Enum.IsDefined(typeof(Nationality), country))
                return BadRequest("Invalid country value.");

            var response = await _movieService.GetAllMoviesByCountryAsync(country);

            return Router.FinalResponse<IEnumerable<MovieDTO>>(response);
        }

        /// <summary>
        /// Retrieves movies released in a specific year.
        /// </summary>
        /// <param name="year">The release year.</param>
        [HttpGet(Router.Movies.GetAllMoviesByReleaseYear)]
        [SwaggerOperation(
            Summary = "Get movies by release year",
            Description = "Retrieves movies released in the specified year.")]
        [ProducesResponseType(typeof(IEnumerable<MovieDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SearchMoviesByReleaseYearAsync(
            [FromQuery] int year)
        {
            if (year < 1888 || year > DateTime.UtcNow.Year + 10)
                return BadRequest("Invalid release year.");

            var response = await _movieService.GetAllMoviesByRealseyearAsync(year);

            return Router.FinalResponse<IEnumerable<MovieDTO>>(response);
        }

        /// <summary>
        /// Retrieves the highest-rated movies.
        /// </summary>
        [HttpGet(Router.Movies.TopRatedMovies)]
        [SwaggerOperation(
            Summary = "Get top-rated movies",
            Description = "Retrieves movies ranked by their ratings.")]
        [ProducesResponseType(typeof(IEnumerable<MovieDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTopRatedMoviesAsync([FromQuery] int top_k = 20)
        {
            var response = await _movieService.GetTopRatedMoviesAsync(top_k);

            return Router.FinalResponse<IEnumerable<MovieDTO>>(response);
        }

        /// <summary>
        /// Retrieves movies ordered by their revenue.
        /// </summary>
        [HttpGet(Router.Movies.OrderMoviesByRevenues)]
        [SwaggerOperation(
            Summary = "Get movies ordered by revenue",
            Description = "Retrieves movies ranked by their revenue.")]
        [ProducesResponseType(typeof(IEnumerable<MovieDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMoviesByRevenueAsync([FromQuery] int top_k)
        {
            var response = await _movieService.GetTopMoviesByRevenuesAsync(top_k);

            return Router.FinalResponse<IEnumerable<MovieDTO>>(response);
        }

        /// <summary>
        /// Retrieves newly released movies.
        /// </summary>
        [HttpGet(Router.Movies.NewReleaseMovies)]
        [SwaggerOperation(
            Summary = "Get new releases",
            Description = "Retrieves recently released movies.")]
        [ProducesResponseType(typeof(IEnumerable<MovieDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetNewReleaseMoviesAsync([FromQuery] int top_k = 10)
        {
            var response = await _movieService.GetNewRealseMoviesAsync(top_k);

            return Router.FinalResponse<IEnumerable<MovieDTO>>(response);
        }

        // =========================================================
        // POST
        // =========================================================

        /// <summary>
        /// Creates a new movie.
        /// </summary>
        /// <param name="createMovieDTO">The movie information and uploaded files.</param>
        [HttpPost(Router.Movies.CreateMovie)]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(
            Summary = "Create a movie",
            Description = "Creates a new movie using form data.")]
        [ProducesResponseType(typeof(MovieDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSingleMovieAsync(
            [FromForm] CreateMovieDTO createMovieDTO)
        {
            var response = await _movieService.CreateMovieAsync(createMovieDTO);

            return Router.FinalResponse<MovieDTO>(response);
        }

        // =========================================================
        // PUT
        // =========================================================

        /// <summary>
        /// Updates an existing movie.
        /// </summary>
        /// <param name="updateMovieDTO">The updated movie information.</param>
        [HttpPut(Router.Movies.UpdateMovie)]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(
            Summary = "Update a movie",
            Description = "Updates an existing movie using form data.")]
        [ProducesResponseType(typeof(MovieDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSingleMovieAsync(
            [FromForm] UpdateMovieDTO updateMovieDTO)
        {
            var response = await _movieService.UpdateMovieAsync(updateMovieDTO);

            return Router.FinalResponse<MovieDTO>(response);
        }

        // =========================================================
        // DELETE
        // =========================================================

        /// <summary>
        /// Deletes a movie.
        /// </summary>
        /// <param name="MovieId">The identifier of the movie to delete.</param>
        [HttpDelete(Router.Movies.DeleteMovie)]
        [SwaggerOperation(
            Summary = "Delete a movie",
            Description = "Deletes a movie using its unique identifier.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSingleMovieAsync(
            [FromRoute] Guid MovieId)
        {
            var response = await _movieService.DeleteMovieAsync(MovieId);

            return Router.FinalResponse<bool>(response);
        }
    }
}
