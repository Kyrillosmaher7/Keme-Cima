
using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Favorites;
using EyeScenceApp.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides API endpoints for managing users' favorite digital content.
    /// Supports retrieving favorites, checking favorite membership,
    /// adding content, removing content, and clearing favorites.
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Authorize]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoritesService _favoritesService;

        /// <summary>
        /// Initializes a new instance of the <see cref="FavoritesController"/> class.
        /// </summary>
        /// <param name="favoritesService">
        /// The service responsible for managing users' favorite content.
        /// </param>
        public FavoritesController(IFavoritesService favoritesService)
        {
            _favoritesService = favoritesService;
        }

        /// <summary>
        /// Retrieves all favorite digital content belonging to the authenticated user.
        /// </summary>
        /// <returns>
        /// An HTTP response containing the user's favorite digital content.
        /// </returns>
        [HttpGet(Router.Favorites.GetAllFavoritesOfUser)]
        [SwaggerOperation(
            Summary = "Get user's favorites",
            Description = "Retrieves all digital content items added to the authenticated user's favorites list.")]
        [ProducesResponseType(typeof(IEnumerable<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetFavoritesOfUserAsync()
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return BadRequest("User identifier is missing from the claims.");

            var response = await _favoritesService.GetFavoritesOfUserAsync(userId);

            return Router.FinalResponse<IEnumerable<DigitalContentDTO>>(response);
        }

        /// <summary>
        /// Retrieves the Favorites List of a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user whose Favorites List is requested.</param>
        /// <returns>The Favorites List of the specified user.</returns>
        [HttpGet(Router.Favorites.GetByUserId)]
        [Authorize]
        [SwaggerOperation(
            Summary = "Get user's Favorites List",
            Description = "Retrieves the Favorites List of a specific user.")]
        [ProducesResponseType(typeof(IEnumerable<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByUserId(string userId)
        {
            if (userId.IsNullOrEmpty())
                return BadRequest("User ID is required.");

            var response = await _favoritesService.GetFavoritesByUserIdAsync(userId);

            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Checks whether a specific digital content item exists in the authenticated user's favorites.
        /// </summary>
        /// <param name="digitalContentId">The identifier of the digital content to check.</param>
        /// <returns>
        /// A Boolean value indicating whether the content exists in the user's favorites.
        /// </returns>
        [HttpGet(Router.Favorites.IsExistinFavorites)]
        [SwaggerOperation(
            Summary = "Check favorite membership",
            Description = "Determines whether a specific digital content item exists in the authenticated user's favorites list.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> IsFavoriteAsync([FromQuery] Guid digitalContentId)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return BadRequest("User identifier is missing from the claims.");

            var dto = new IsDigitalContentToUserFavoriteListDTO
            {
                UserId = userId,
                DigitalContentId = digitalContentId
            };

            var response = await _favoritesService.IsFavoriteAsync(dto);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Adds a digital content item to the authenticated user's favorites.
        /// </summary>
        /// <param name="digitalContentId">The identifier of the digital content to add.</param>
        /// <returns>
        /// An HTTP response indicating whether the content was successfully added.
        /// </returns>
        [HttpPost(Router.Favorites.AddToFavoritesList)]
        [SwaggerOperation(
            Summary = "Add content to favorites",
            Description = "Adds a digital content item to the authenticated user's favorites list.")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddToFavoritesListAsync([FromRoute] Guid Id)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return BadRequest("User identifier is missing from the claims.");

            var dto = new AddDigitalContentToUserFavoriteListDTO
            {
                UserId = userId,
                DigitalContentId = Id
            };

            var response = await _favoritesService.AddFavoriteAsync(dto);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Removes a specific digital content item from the authenticated user's favorites.
        /// </summary>
        /// <param name="Id">The information identifying the DigitalContent to remove.</param>
        /// <returns>
        /// An HTTP response indicating whether the content was successfully removed.
        /// </returns>
        [HttpDelete(Router.Favorites.DeleteFromFavoritesList)]
        [SwaggerOperation(
            Summary = "Remove content from favorites",
            Description = "Removes a specific digital content item from the authenticated user's favorites list.")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteFromFavoritesListAsync([FromBody] Guid Id)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return BadRequest("User identifier is missing from the claims.");

            var dto = new DeleteDigitalContentToUserFavoriteListDTO
            {
                ContentId = Id,
                UserId = userId
            };

            var response = await _favoritesService.DeleteFavoriteAsync(dto);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Removes all favorite digital content belonging to the authenticated user.
        /// </summary>
        /// <returns>
        /// An HTTP response indicating whether the favorites list was successfully cleared.
        /// </returns>
        [HttpDelete(Router.Favorites.ClearFavorites)]
        [SwaggerOperation(
            Summary = "Clear user's favorites",
            Description = "Removes all digital content items from the authenticated user's favorites list.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ClearFavoritesAsync()
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return BadRequest("User identifier is missing from the claims.");

            var response = await _favoritesService.ClearFavoritesAsync(userId);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Gets the authenticated user's identifier from the JWT claims.
        /// </summary>
        /// <returns>The user identifier, or null if it is unavailable.</returns>
        private string? GetCurrentUserId()
        {
            return User.FindFirst("sub")?.Value
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
