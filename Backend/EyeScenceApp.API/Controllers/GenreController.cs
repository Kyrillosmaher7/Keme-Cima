using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Genres;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides API endpoints for managing movie and series genres.
    /// Supports retrieving genres, creating new genres,
    /// updating existing genres, and deleting genres.
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    public class GenreController : ControllerBase
    {
        private readonly IGenreService _genreService;
        private readonly IDigitalContentService _digitlContentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenreController"/> class.
        /// </summary>
        /// <param name="genreService">
        /// The service responsible for genre management operations.
        /// </param>        
        /// <param name="digitlContentService">
        /// The service responsible for Digital Content management operations.
        /// </param>
        public GenreController(IGenreService genreService, IDigitalContentService digitlContentService)
        {
            _genreService = genreService;
            _digitlContentService = digitlContentService;
        }

        /// <summary>
        /// Retrieves a genre by its unique identifier.
        /// </summary>
        /// <param name="Id">
        /// The unique identifier of the genre.
        /// </param>
        /// <returns>
        /// An HTTP response containing the requested genre details.
        /// </returns>
        [HttpGet(Router.Genres.GetById)]
        [SwaggerOperation(
            Summary = "Get genre by ID",
            Description = "Retrieves the details of a specific genre using its unique identifier.")]
        [ProducesResponseType(typeof(GenreDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById([FromRoute] int Id)
        {
           
            var response = await _genreService.GetGenreByIdAsync(Id);
            return Router.FinalResponse<GenreDTO>(response);
        }

        /// <summary>
        /// Retrieves a genre by its name.
        /// </summary>
        /// <param name="name">
        /// The name of the genre to retrieve.
        /// </param>
        /// <returns>
        /// An HTTP response containing the matching genre details.
        /// </returns>
        [HttpGet(Router.Genres.GetGenreByName)]
        [SwaggerOperation(
            Summary = "Get genre by name",
            Description = "Searches for and retrieves a genre using its name.")]
        [ProducesResponseType(typeof(GenreDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByName(
            [FromRoute] string name)
        {
            var response = await _genreService.GetGenreByNameAsync(name);
            return Router.FinalResponse<GenreDTO>(response);
        }

        /// <summary>
        /// Retrieves all available genres.
        /// </summary>
        /// <remarks>
        /// Returns the complete collection of genres registered
        /// in the Eye Scene application.
        /// </remarks>
        /// <returns>
        /// An HTTP response containing a collection of genre details.
        /// </returns>
        [HttpGet(Router.Genres.GetAll)]
        [SwaggerOperation(
            Summary = "Get all genres",
            Description = "Retrieves all genres registered in the Eye Scene application.")]
        [ProducesResponseType(typeof(IEnumerable<GenreDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _genreService.GetAllAsync();
            return Router.FinalResponse<IEnumerable<GenreDTO>>(response);
        }
        /// <summary>
        /// Retrieves all Digital Contents  wihin genre.
        /// </summary>
        /// <remarks>
        /// Returns the complete collection of genres registered
        /// in the Eye Scene application.
        /// </remarks>
        /// <returns>
        /// An HTTP response containing a collection of genre details.
        /// </returns>
        [HttpGet(Router.Genres.GetDigitalContentsInGenre)]
        [SwaggerOperation(
            Summary = "Get all Digital Contents In genre",
            Description = "Retrieves all Digital Contents  wihin genres registered in the Eye Scene application.")]
        [ProducesResponseType(typeof(PaginatedResult<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllDigitalContentInGenre([FromRoute] int genreId)
        {
            var response = await _digitlContentService.GetDigitalContentsInGenre(genreId);
            return Router.FinalResponse<PaginatedResult<DigitalContentDTO>>(response);
        }

        /// <summary>
        /// Creates a new genre.
        /// </summary>
        /// <remarks>
        /// Accepts multipart/form-data to support genre information
        /// and optional file uploads, such as a genre logo.
        /// </remarks>
        /// <param name="dto">
        /// Contains the information required to create a new genre.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the genre was successfully created.
        /// </returns>
        [HttpPost(Router.Genres.CreateGenre)]
        [SwaggerOperation(
            Summary = "Create a new genre",
            Description = "Creates a new genre using the supplied genre information and optional uploaded files.")]
        [Consumes("multipart/form-data")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateGenre(
            [FromForm] CreateGenreDTO dto)
        {
            var response = await _genreService.CreateGenreAsync(dto);
            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Updates an existing genre.
        /// </summary>
        /// <remarks>
        /// Accepts multipart/form-data to support updating genre information
        /// and replacing its associated logo or uploaded files.
        /// </remarks>
        /// <param name="dto">
        /// Contains the genre identifier and the updated genre information.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the genre was successfully updated.
        /// </returns>
        [HttpPut(Router.Genres.UpdateGenre)]
        [SwaggerOperation(
            Summary = "Update an existing genre",
            Description = "Updates an existing genre using its identifier and the supplied genre information.")]
        [Consumes("multipart/form-data")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateGenre(
            [FromForm] UpdateGenreDTO dto)
        {
            var response = await _genreService.UpdateGenreAsync(dto);
            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Deletes an existing genre.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the genre to delete.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the genre was successfully deleted.
        /// </returns>
        [HttpDelete(Router.Genres.DeleteGenre)]
        [SwaggerOperation(
            Summary = "Delete a genre",
            Description = "Deletes an existing genre using its unique identifier.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteGenre(
            [FromRoute] int id)
        {
            var response = await _genreService.DeleteAsync(id);
            return Router.FinalResponse<bool>(response);
        }
    }
}