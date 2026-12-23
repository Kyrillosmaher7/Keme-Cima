
using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.DTOs.SingleDocumentries;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides endpoints for retrieving and managing documentaries.
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    public class DocumantriesController : ControllerBase
    {
        private readonly ISingleDocumantryService _singleDocumantryService;

        public DocumantriesController(
            ISingleDocumantryService singleDocumantryService)
        {
            _singleDocumantryService = singleDocumantryService;
        }

        // =========================================================
        // GET
        // =========================================================

        /// <summary>
        /// Retrieves all documentaries.
        /// </summary>
        [HttpGet(Router.Documantries.GetAll)]
        [SwaggerOperation(
            Summary = "Get all documentaries",
            Description = "Retrieves the complete collection of documentaries.")]
        [ProducesResponseType(typeof(PaginatedResult<DocumantaryDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDocumantriesAsync(int pageNumber = 1, int pageSize = 20)
        {
            var response = await _singleDocumantryService.GetAllDocumantriesAsync(pageNumber, pageSize);

            return Router.FinalResponse<PaginatedResult<DocumantaryDTO>>(response);
        }

        /// <summary>
        /// Retrieves a documentary by its unique identifier.
        /// </summary>
        /// <param name="Id">The documentary identifier.</param>
        [HttpGet(Router.Documantries.GetDocumantryById)]
        [SwaggerOperation(
            Summary = "Get documentary by ID",
            Description = "Retrieves the details of a specific documentary.")]
        [ProducesResponseType(typeof(DocumantaryDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSingleDocumantryAsync(
            [FromRoute] Guid Id)
        {
            var response = await _singleDocumantryService.GetSingleDocumantryAsync(Id);

            return Router.FinalResponse<DocumantaryDTO>(response);
        }

        /// <summary>
        /// Searches documentaries by title.
        /// </summary>
        /// <param name="searchTerm">The title or part of the title to search for.</param>
        [HttpGet(Router.Documantries.SearchDocumantries)]
        [SwaggerOperation(
            Summary = "Search documentaries by title",
            Description = "Returns documentaries matching the supplied search term.")]
        [ProducesResponseType(typeof(IEnumerable<DocumantaryDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SearchDocumantriesAsync(
            [FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest("Search term cannot be empty.");

            var response = await _singleDocumantryService
                .SearchDocumantriesByTiltle(searchTerm.Trim());

            return Router.FinalResponse<IEnumerable<DocumantaryDTO>>(response);
        }

        /// <summary>
        /// Retrieves documentaries produced in a specific country.
        /// </summary>
        /// <param name="country">The country nationality value.</param>
        [HttpGet(Router.Documantries.SearchDocumantriesByCountry)]
        [SwaggerOperation(
            Summary = "Get documentaries by country",
            Description = "Retrieves documentaries filtered by their country of origin.")]
        [ProducesResponseType(typeof(IEnumerable<DocumantaryDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SearchDocumantriesByCountryAsync(
            [FromQuery] Nationality country)
        {
            if (!Enum.IsDefined(typeof(Nationality), country))
                return BadRequest("Invalid country value.");

            var response = await _singleDocumantryService
                .GetAllDocumantriesByCountryAsync(country);

            return Router.FinalResponse<IEnumerable<DocumantaryDTO>>(response);
        }

        /// <summary>
        /// Retrieves documentaries released in a specific year.
        /// </summary>
        /// <param name="year">The release year.</param>
        [HttpGet(Router.Documantries.GetAllDocumantriesByReleaseYear)]
        [SwaggerOperation(
            Summary = "Get documentaries by release year",
            Description = "Retrieves documentaries released in the specified year.")]
        [ProducesResponseType(typeof(IEnumerable<DocumantaryDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SearchDocumantriesByReleaseYearAsync(
            [FromQuery] int year)
        {
            if (year < 1888 || year > DateTime.UtcNow.Year + 10)
                return BadRequest("Invalid release year.");

            var response = await _singleDocumantryService
                .GetAllDocumantriesByRealseyearAsync(year);

            return Router.FinalResponse<IEnumerable<DocumantaryDTO>>(response);
        }

        /// <summary>
        /// Retrieves the highest-rated documentaries.
        /// </summary>
        [HttpGet(Router.Documantries.TopRatedDocumantries)]
        [SwaggerOperation(
            Summary = "Get top-rated documentaries",
            Description = "Retrieves documentaries ranked by their ratings.")]
        [ProducesResponseType(typeof(IEnumerable<DocumantaryDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTopRatedDocumantriesAsync()
        {
            var response = await _singleDocumantryService.getTopRatedDocumantries();

            return Router.FinalResponse<IEnumerable<DocumantaryDTO>>(response);
        }

        /// <summary>
        /// Retrieves newly released documentaries.
        /// </summary>
        [HttpGet(Router.Documantries.NewReleaseDocumantries)]
        [SwaggerOperation(
            Summary = "Get new documentary releases",
            Description = "Retrieves recently released documentaries.")]
        [ProducesResponseType(typeof(IEnumerable<DocumantaryDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetNewReleaseDocumantriesAsync()
        {
            var response = await _singleDocumantryService.GetNewRealseDocumantries();

            return Router.FinalResponse<IEnumerable<DocumantaryDTO>>(response);
        }

        // =========================================================
        // POST
        // =========================================================

        /// <summary>
        /// Creates a new documentary.
        /// </summary>
        /// <param name="createDocumantaryDTO">The documentary information and uploaded files.</param>
        [HttpPost(Router.Documantries.CreateDocumantry)]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(
            Summary = "Create a documentary",
            Description = "Creates a new documentary using form data.")]
        [ProducesResponseType(typeof(DocumantaryDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSingleDocumantryAsync(
            [FromForm] CreateDocumantryDTO createDocumantaryDTO)
        {
            var response = await _singleDocumantryService
                .CreateSingleDocumantryAsync(createDocumantaryDTO);

            return Router.FinalResponse<DocumantaryDTO>(response);
        }

        // =========================================================
        // PUT
        // =========================================================

        /// <summary>
        /// Updates an existing documentary.
        /// </summary>
        /// <param name="updateDocumantaryDTO">The updated documentary information.</param>
        [HttpPut(Router.Documantries.UpdateDocumantry)]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(
            Summary = "Update a documentary",
            Description = "Updates an existing documentary using form data.")]
        [ProducesResponseType(typeof(DocumantaryDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSingleDocumantryAsync(
            [FromForm] UpdateDocumantryDTO updateDocumantaryDTO)
        {
            var response = await _singleDocumantryService
                .UpdateSingleDocumantryAsync(updateDocumantaryDTO);

            return Router.FinalResponse<DocumantaryDTO>(response);
        }

        // =========================================================
        // DELETE
        // =========================================================

        /// <summary>
        /// Deletes a documentary.
        /// </summary>
        /// <param name="documantryId">The documentary identifier.</param>
        [HttpDelete(Router.Documantries.DeleteDocumantry)]
        [SwaggerOperation(
            Summary = "Delete a documentary",
            Description = "Deletes a documentary using its unique identifier.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSingleDocumantryAsync(
            [FromRoute] Guid documantryId)
        {
            var response = await _singleDocumantryService
                .DeleteSingleDocumantryAsync(documantryId);

            return Router.FinalResponse<bool>(response);
        }
    }
}
