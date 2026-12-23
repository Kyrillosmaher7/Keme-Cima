using System.Security.Claims;

using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.FiltrationTools;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides API endpoints for managing digital content and its associated relationships.
    /// Supports managing genres, actors, crew members, and awards associated with digital content.
    /// </summary>
    [ApiController]
    [Produces("application/json")]

    public class DigitalContentController : ControllerBase
    {
        private readonly IDigitalContentService _digitalContentService;
        private readonly ICelebirtyService _celebirtyService;
        /// <summary>
        /// Initializes a new instance of the <see cref="DigitalContentController"/> class.
        /// </summary>
        /// <param name="digitalContentService">
        /// The service responsible for managing digital content.
        /// </param>       
        /// <param name="celebirtyService">
        /// The service responsible for managing Celebirty content.
        /// </param>
        public DigitalContentController(IDigitalContentService digitalContentService, ICelebirtyService celebirtyService)
        {
            _digitalContentService = digitalContentService;
            _celebirtyService = celebirtyService;
        }

        // =========================================================
        // Digital Content Retrieval
        // =========================================================

        /// <summary>
        /// Retrieves all digital content using pagination.
        /// </summary>
        /// <param name="pageNumber">The requested page number. Defaults to 1.</param>
        /// <param name="pageSize">The number of content items per page. Defaults to 20.</param>
        /// <returns>A paginated collection of digital content.</returns>
        [HttpGet(Router.DigitalContents.GetAll)]
        [SwaggerOperation(
            Summary = "Get all digital content",
            Description = "Retrieves movies, series, and documentaries using pagination.")]
        [ProducesResponseType(typeof(PaginatedResult<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<DigitalContentDTO>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllDigitalContent([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("Page number must be greater than zero and page size must be between 1 and 100.");

            var response = await _digitalContentService.GetAllDigitalContentAsync(
                pageNumber,
                pageSize);

            return Router.FinalResponse<PaginatedResult<DigitalContentDTO>>(response);
        }

        /// <summary>
        /// Retrieves a digital content item by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the digital content.</param>
        /// <returns>The requested digital content.</returns>
        [HttpGet(Router.DigitalContents.GetById)]
        [SwaggerOperation(
            Summary = "Get digital content by ID",
            Description = "Retrieves a specific movie, series, or documentary using its unique identifier.")]
        [ProducesResponseType(typeof(DigitalContentDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDigitalContentById([FromRoute] Guid Id)
        {
            var response = await _digitalContentService.GetByIdAsync(Id);

            return Router.FinalResponse<DigitalContentDTO>(response);
        }

        /// <summary>
        /// Searches digital content by title or other supported search fields.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="pageNumber">The requested page number. Defaults to 1.</param>
        /// <param name="pageSize">The number of content items per page. Defaults to 20.</param>
        /// <returns>A collection of matching digital content.</returns>
        [HttpGet(Router.DigitalContents.Search)]
        [SwaggerOperation(
            Summary = "Search digital content",
            Description = "Searches across movies, series, and documentaries using a search term and pagination.")]
        [ProducesResponseType(typeof(PaginatedResult<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<DigitalContentDTO>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchDigitalContent(
            [FromQuery] string searchTerm,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest("Search term cannot be empty.");

            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("Page number must be greater than zero and page size must be between 1 and 100.");

            var response = await _digitalContentService.SearchDigitalContentAsync(
                searchTerm,
                pageNumber,
                pageSize);

            return Router.FinalResponse<PaginatedResult<DigitalContentDTO>>(response);
        }
        /// <summary>
        /// Searches digital content (movies, series, documentaries) by a semantic search query.
        /// </summary>
        /// <param name="query">The search term. Must not be empty or whitespace.</param>
        /// <param name="limit">Maximum number of results to return. Defaults to 12.</param>
        /// <returns>A collection of matching digital content.</returns>
        /// <response code="200">Matching content returned.</response>
        /// <response code="400">The search term was empty or invalid.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpGet(Router.DigitalContents.SemanticSearch)]
        [SwaggerOperation(
            Summary = "Semantic search for digital content",
            Description = "Searches across movies, series, and documentaries using a semantic query string.")]
        [ProducesResponseType(typeof(IEnumerable<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SemanticSearchDigitalContent(
            [FromQuery] string query,
            [FromQuery] int limit = 12)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new Response<object> { /* set error fields per your Response<T> shape */ });

            if (limit <= 0)
                return BadRequest(new Response<object> { /* "limit must be greater than zero" */ });

            var response = await _digitalContentService.SemanticSearchInContentsAsync(query, limit);
            return Router.FinalResponse<IEnumerable<DigitalContentDTO>>(response);
        }

        /// <summary>
        /// Retrieves digital content similar to the specified content item.
        /// </summary>
        /// <param name="Id">The id of the source digital content.</param>
        /// <param name="topK">Number of similar items to return. Defaults to 12.</param>
        /// <returns>A collection of similar digital content.</returns>
        /// <response code="200">Similar content returned.</response>
        /// <response code="400">The id was empty or <paramref name="topK"/> was invalid.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpGet(Router.DigitalContents.Similars)]   
        [SwaggerOperation(
            Summary = "Get similar digital content",
            Description = "Returns content similar to the item identified by id, ordered by semantic similarity.")]
        [ProducesResponseType(typeof(IEnumerable<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSimilarDigitalContents( [FromRoute] Guid Id, [FromQuery(Name = "top_k")] int topK = 12)
        {
            if (Id == Guid.Empty)
                return BadRequest(new Response<object> { /* "id must be a non-empty GUID" */ });

            if (topK <= 0)
                return BadRequest(new Response<object> { /* "top_k must be greater than zero" */ });

            var response = await _digitalContentService.GetSimilarContentsAsync(Id, topK);
            return Router.FinalResponse<IEnumerable<DigitalContentDTO>>(response);
        }


        /// <summary>
        /// Filter digital content by supported search fields.
        /// </summary>
        /// <param name="filter">The Available search feilds.</param>
        /// <param name="pageNumber">The requested page number. Defaults to 1.</param>
        /// <param name="pageSize">The number of content items per page. Defaults to 20.</param>
        /// <returns>A collection of matching digital content.</returns>
        [HttpGet(Router.DigitalContents.Filter)]
        [SwaggerOperation(
            Summary = "Filter digital content",
            Description = "Filter across movies, series, and documentaries using a filters and pagination.")]
        [ProducesResponseType(typeof(PaginatedResult<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<DigitalContentDTO>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> FilterDigitalContents([FromQuery] DigitalContentFilterDTO filter, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var response = await _digitalContentService.FilterDigitalContentsAsync(filter, pageNumber, pageSize);
            return Router.FinalResponse<PaginatedResult<DigitalContentDTO>>(response);
        }

        /// <summary>
        /// Retrieves the crew and cast associated with a digital content item.
        /// </summary>
        /// <param name="Id">The unique identifier of the digital content.</param>
        /// <returns>The crew and cast members associated with the requested digital content.</returns>
        [HttpGet(Router.DigitalContents.GetCrewAndCast)]
        [SwaggerOperation(
            Summary = "Get digital content crew and cast",
            Description = "Retrieves the crew and cast members associated with a specific movie, series, or documentary using its unique identifier.")]
        [ProducesResponseType(typeof(IEnumerable<CrewDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDigitalContentCrewAndCast([FromRoute] Guid Id)
        {
            var response = await _celebirtyService.GetDigitalContentCrewAsync(Id);

            return Router.FinalResponse<IEnumerable<CrewDTO>>(response);
        }

        //  <summary>
        //  Retrieves Top Rated digital content  In Selected Genre.
        //  </summary>
        //  <param name="genreId">The Id for the selected genre </param>
        //  <param name="pageNumber">The requested page number. Defaults to 1.</param>
        //  <param name="pageSize">The number of content items per page. Defaults to 20.</param>
        //  <returns>A collection of Top rated digital content  In Selected Genre.</returns>

        [HttpGet(Router.DigitalContents.GetTopRatedInGenre)]
        [SwaggerOperation(
           Summary = "Get Top Rated digital content In Selected Genre. ",
           Description = "Retrieves top rated movies, series, and documentaries in selected genre ranked by rated counts and rates values.")]
        [ProducesResponseType(typeof(PaginatedResult<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<DigitalContentDTO>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTopRatedDigitalContentsInGenre(int genreId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("Page number must be greater than zero and page size must be between 1 and 100.");

            var response = await _digitalContentService.GetTopRatedDigitalContentInGenreAsync(
                genreId,
                pageNumber,
                pageSize);

            return Router.FinalResponse<PaginatedResult<DigitalContentDTO>>(response);
        }

        //  <summary>
        //  Retrieves Top Rated digital content.
        //  </summary>
        //  <param name="pageNumber">The requested page number. Defaults to 1.</param>
        //  <param name="pageSize">The number of content items per page. Defaults to 20.</param>
        //  <returns>A collection of Top rated digital content.</returns>

        [HttpGet(Router.DigitalContents.GetTopRated)]
        [SwaggerOperation(
           Summary = "Get Top Rated digital content",
           Description = "Retrieves top rated movies, series, and documentaries ranked by rated counts and rates values.")]
        [ProducesResponseType(typeof(PaginatedResult<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<DigitalContentDTO>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTopRatedDigitalContents(
           [FromQuery] int pageNumber = 1,
           [FromQuery] int pageSize = 20)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("Page number must be greater than zero and page size must be between 1 and 100.");

            var response = await _digitalContentService.GetTopRatedDigitalContentAsync(
                pageNumber,
                pageSize);

            return Router.FinalResponse<PaginatedResult<DigitalContentDTO>>(response);
        }

        /// <summary>
        /// Retrieves trending digital content.
        /// </summary>
        /// <param name="pageNumber">The requested page number. Defaults to 1.</param>
        /// <param name="pageSize">The number of content items per page. Defaults to 20.</param>
        /// <returns>A collection of trending digital content.</returns>
        [HttpGet(Router.DigitalContents.GetTrending)]
        [SwaggerOperation(
            Summary = "Get trending digital content",
            Description = "Retrieves trending movies, series, and documentaries ranked by their popularity.")]
        [ProducesResponseType(typeof(PaginatedResult<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTrendingDigitalContent([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("Page number must be greater than zero and page size must be between 1 and 100.");

            var response = await _digitalContentService.GetTrendingDigitalContentAsync(
                pageNumber,
                pageSize);

            return Router.FinalResponse<PaginatedResult<DigitalContentDTO>>(response);
        }

        /// <summary>
        /// Retrieves New Realse digital content.
        /// </summary>
        /// <param name="pageNumber">The requested page number. Defaults to 1.</param>
        /// <param name="pageSize">The number of content items per page. Defaults to 20.</param>
        /// <returns>A collection of NewRealse digital content.</returns>
        [HttpGet(Router.DigitalContents.GetNewRealse)]
        [SwaggerOperation(
            Summary = "Get New Realse digital content",
            Description = "Retrieves New Realse movies, series, and documentaries ranked by their popularity.")]
        [ProducesResponseType(typeof(PaginatedResult<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetNewRealseDigitalContent([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("Page number must be greater than zero and page size must be between 1 and 100.");

            var response = await _digitalContentService.GetNewRealseDigitalContentAsync(
                pageNumber,
                pageSize);

            return Router.FinalResponse<PaginatedResult<DigitalContentDTO>>(response);

        }

        /// <summary>
        /// Retrieves For User digital content.
        /// </summary>
        /// <param name="pageNumber">The requested page number. Defaults to 1.</param>
        /// <param name="pageSize">The number of content items per page. Defaults to 20.</param>
        /// <returns>A collection of For User digital content.</returns>
        [Authorize]
        [HttpGet(Router.DigitalContents.GetForUser)]
        [SwaggerOperation(
            Summary = "Get digital content Recommended For User",
            Description = "Retrieves  movies, series, and documentaries Recommended For User.")]
        [ProducesResponseType(typeof(PaginatedResult<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetForUserDigitalContent([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var response = await _digitalContentService.GetForUserDigitalContentAsync(userId, pageNumber, pageSize);

            return Router.FinalResponse<PaginatedResult<DigitalContentDTO>>(response);
        }

        private string? GetCurrentUserId() =>
            User.FindFirst("sub")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


        // =========================================================
        // Genre Management
        // =========================================================

        /// <summary>
        /// Associates a genre with a specific digital content item.
        /// </summary>
        /// <param name="Id">The identifier of the digital content.</param>
        /// <param name="genreId">The identifier of the genre to associate.</param>
        /// <returns>An HTTP response indicating whether the genre was added successfully.</returns>
        [HttpPost(Router.DigitalContents.AddGenreToDigitalContent)]
        [SwaggerOperation(
            Summary = "Add genre to digital content",
            Description = "Associates an existing genre with a movie, series, documentary, or other digital content.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddGenreToDigitalContent(
            [FromRoute] Guid Id,
            [FromRoute] byte genreId)
        {
            var request = new AddGenreToDigitalContentRequest
            {
                DigitalContentId = Id,
                GenreId = genreId
            };

            var response = await _digitalContentService.AddGenreToDigitalContentAsync(request);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Removes a genre association from a specific digital content item.
        /// </summary>
        /// <param name="Id">The identifier of the digital content.</param>
        /// <param name="genreId">The identifier of the genre to remove.</param>
        /// <returns>An HTTP response indicating whether the genre was removed successfully.</returns>
        [HttpDelete(Router.DigitalContents.RemoveGenre)]
        [SwaggerOperation(
            Summary = "Remove genre from digital content",
            Description = "Removes the association between a genre and a specific digital content item.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteGenreFromDigitalContent(
            [FromRoute] Guid Id,
            [FromRoute] byte genreId)
        {
            var request = new DeleteGenreFromDigitalContentRequest
            {
                DigitalContentId = Id,
                GenreId = genreId
            };

            var response = await _digitalContentService.DeleteGenreFromDigitalContentAsync(request);

            return Router.FinalResponse<bool>(response);
        }

        // =========================================================
        // Cast Management
        // =========================================================

        /// <summary>
        /// Adds an actor to the cast of a specific digital content item.
        /// </summary>
        /// <param name="Id">The identifier of the digital content.</param>
        /// <param name="actorId">The identifier of the actor to add.</param>
        /// <returns>An HTTP response indicating whether the actor was added successfully.</returns>
        [HttpPost(Router.DigitalContents.AddActorToDigitalContentCast)]
        [SwaggerOperation(
            Summary = "Add actor to digital content cast",
            Description = "Associates an existing actor with the cast of a specific digital content item.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddActorToDigitalContentCast(
            [FromRoute] Guid Id,
            [FromRoute] Guid actorId)
        {
            var request = new AddActorToDigitalContentCastRequest
            {
                DigitalContentId = Id,
                ActorId = actorId
            };

            var response = await _digitalContentService.AddActorToDigitalContentCastAsync(request);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Removes an actor from the cast of a specific digital content item.
        /// </summary>
        /// <param name="Id">The identifier of the digital content.</param>
        /// <param name="actorId">The identifier of the actor to remove.</param>
        /// <returns>An HTTP response indicating whether the actor was removed successfully.</returns>
        [HttpDelete(Router.DigitalContents.RemoveActor)]
        [SwaggerOperation(
            Summary = "Remove actor from digital content cast",
            Description = "Removes an actor's association with the cast of a specific digital content item.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RemoveActorFromDigitalContent(
            [FromRoute] Guid Id,
            [FromRoute] Guid actorId)
        {
            var request = new DeleteActorFromDigitalContentCastRequest
            {
                DigitalContentId = Id,
                ActorId = actorId
            };

            var response = await _digitalContentService.DeleteActorFromDigitalContentCastAsync(request);

            return Router.FinalResponse<bool>(response);
        }

        // =========================================================
        // Crew Management
        // =========================================================

        /// <summary>
        /// Adds a crew member to a specific digital content item.
        /// </summary>
        /// <param name="Id">The identifier of the digital content.</param>
        /// <param name="crewId">The identifier of the crew member to add.</param>
        /// <returns>An HTTP response indicating whether the crew member was added successfully.</returns>
        [HttpPost(Router.DigitalContents.AddCrewMemberToDigitalContent)]
        [SwaggerOperation(
            Summary = "Add crew member to digital content",
            Description = "Associates an existing crew member with a specific digital content item.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCrewMemberToDigitalContentCast(
            [FromRoute] Guid Id,
            [FromRoute] Guid crewId)
        {
            var request = new AddCrewMemberFromDigitalContentCastRequest
            {
                DigitalContentId = Id,
                CrewId = crewId
            };

            var response = await _digitalContentService.AddCrewMemberToDigitalContentAsync(request);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Removes a crew member from a specific digital content item.
        /// </summary>
        /// <param name="Id">The identifier of the digital content.</param>
        /// <param name="crewId">The identifier of the crew member to remove.</param>
        /// <returns>An HTTP response indicating whether the crew member was removed successfully.</returns>
        [HttpDelete(Router.DigitalContents.RemoveCrewMember)]
        [SwaggerOperation(
            Summary = "Remove crew member from digital content",
            Description = "Removes a crew member's association with a specific digital content item.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RemoveCrewMemberFromDigitalContent(
            [FromRoute] Guid Id,
            [FromRoute] Guid crewId)
        {
            var request = new DeleteCrewMemberFromDigitalContentCastRequest
            {
                DigitalContentId = Id,
                CrewId = crewId
            };

            var response = await _digitalContentService.DeleteCrewMemberFromDigitalContentAsync(request);

            return Router.FinalResponse<bool>(response);
        }

        // =========================================================
        // Award Management
        // =========================================================

        /// <summary>
        /// Associates an award with a specific digital content item.
        /// </summary>
        /// <param name="request">The award and digital content association details.</param>
        /// <returns>An HTTP response indicating whether the award was associated successfully.</returns>
        [HttpPost(Router.DigitalContents.AddAwardToDigitalContent)]
        [SwaggerOperation(
            Summary = "Add award to digital content",
            Description = "Associates an award with a specific movie, series, documentary, or other digital content.")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddAwardToDigitalContent(
            [FromBody] AddAwardToDigitalContentRequest request)
        {
            var response = await _digitalContentService.AddAwardToDigitalContentAsync(request);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Removes an award association from a specific digital content item.
        /// </summary>
        /// <param name="Id">The identifier of the digital content.</param>
        /// <param name="awardId">The identifier of the award to remove.</param>
        /// <returns>An HTTP response indicating whether the award was removed successfully.</returns>
        [HttpDelete(Router.DigitalContents.RemoveAward)]
        [SwaggerOperation(
            Summary = "Remove award from digital content",
            Description = "Removes the association between an award and a specific digital content item.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAwardFromDigitalContent(
            [FromRoute] Guid Id,
            [FromRoute] Guid awardId)
        {
            var request = new DeleteAwardFromDigitalContentRequest
            {
                DigitalContentId = Id,
                AwardId = awardId
            };

            var response = await _digitalContentService.DeleteAwardFromDigitalContentAsync(request);

            return Router.FinalResponse<bool>(response);
        }
    }
}
