
using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.WatchList;
using EyeScenceApp.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.Annotations;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides API endpoints for managing users' personal watchlists.
    /// Supports retrieving favorite content, checking watchlist membership,
    /// adding content, removing content, and clearing watchlists.
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Authorize]
    public class WatchListController : ControllerBase
    {
        private readonly IWatchListService _watchListService;

        /// <summary>
        /// Initializes a new instance of the <see cref="WatchListController"/> class.
        /// </summary>
        /// <param name="watchListService">
        /// The service responsible for managing user watchlists.
        /// </param>
        public WatchListController(IWatchListService watchListService)
        {
            _watchListService = watchListService;
        }

        /// <summary>
        /// Retrieves all favorite digital content in the authenticated user's watchlist.
        /// </summary>
        /// <returns>
        /// An HTTP response containing the user's favorite digital content.
        /// </returns>
        [HttpGet(Router.WatchList.GetAllForUser)]
        [SwaggerOperation(
            Summary = "Get user's watchlist",
            Description = "Retrieves all favorite digital content associated with the authenticated user.")]
        [ProducesResponseType(typeof(IEnumerable<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllWatchListForUserAsync()
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return BadRequest("User identifier is missing from the claims.");

            var response = await _watchListService.GetUserWatchListAsync(userId);

            return Router.FinalResponse<IEnumerable<DigitalContentDTO>>(response);
        }
        /// <summary>
        /// Retrieves the watchList of a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user whose watchList is requested.</param>
        /// <returns>The watchList of the specified user.</returns>
        [HttpGet(Router.WatchList.GetByUserId)]
        [Authorize]
        [SwaggerOperation(
            Summary = "Get user's watchList",
            Description = "Retrieves the watchList of a specific user.")]
        [ProducesResponseType(typeof(IEnumerable<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByUserId(string userId)
        {
            if (userId.IsNullOrEmpty())
                return BadRequest("User ID is required.");

            var response = await _watchListService.GetWatchListByUserIdAsync(userId);

            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Checks whether a specific digital content item exists in the authenticated user's watchlist.
        /// </summary>
        /// <param name="digitalContentId">The digital content identifier.</param>
        /// <returns>
        /// A Boolean value indicating whether the content exists in the user's watchlist.
        /// </returns>
        [HttpGet(Router.WatchList.IsInWatchList)]
        [SwaggerOperation(
            Summary = "Check watchlist membership",
            Description = "Determines whether a specific digital content item exists in the authenticated user's watchlist.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> IsInWatchListAsync([FromRoute] Guid digitalContentId)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return BadRequest("User identifier is missing from the claims.");

            var dto = new IsDigitalContentInUserWatchListDTO
            {
                UserId = userId,
                DigitalContentId = digitalContentId
            };

            var response = await _watchListService.IsInWatchListAsync(dto);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Adds digital content to the authenticated user's watchlist.
        /// </summary>
        /// <param name="digitalContentId">The digital content identifier to add.</param>
        /// <returns>An HTTP response indicating whether the content was successfully added.</returns>
        [HttpPost(Router.WatchList.AddToWatchList)]
        [SwaggerOperation(
            Summary = "Add content to watchlist",
            Description = "Adds a digital content item to the authenticated user's personal watchlist.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddToWatchListAsync([FromRoute] Guid digitalContentId)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return BadRequest("User identifier is missing from the claims.");

            var dto = new AddDigitalContentToUserWatchListDTO
            {
                UserId = userId,
                DigitalContentId = digitalContentId
            };

            var response = await _watchListService.AddToWatchListAsync(dto);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Removes a specific digital content item from the authenticated user's watchlist.
        /// </summary>
        /// <param name="Id">The WatchList identifier to remove.</param>
        /// <returns>An HTTP response indicating whether the content was successfully removed.</returns>
        [HttpDelete(Router.WatchList.DeleteFromWatchList)]
        [SwaggerOperation(
            Summary = "Remove content from watchlist",
            Description = "Removes a specific digital content item from the authenticated user's personal watchlist.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteFromWatchListAsync([FromRoute] Guid Id)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return BadRequest("User identifier is missing from the claims.");

            var dto = new DeleteDigitalContentFromUserWatchListDTO
            {
                WatchListId = Id,
                UserId = userId
            };

            var response = await _watchListService.DeleteFromWatchListAsync(dto);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Removes all digital content from the authenticated user's watchlist.
        /// </summary>
        /// <returns>An HTTP response indicating whether the watchlist was successfully cleared.</returns>
        [HttpDelete(Router.WatchList.ClearWatchList)]
        [SwaggerOperation(
            Summary = "Clear user's watchlist",
            Description = "Removes all digital content items from the authenticated user's watchlist.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ClearWatchListAsync()
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return BadRequest("User identifier is missing from the claims.");

            var response = await _watchListService.ClearWatchListAsync(userId);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Gets the authenticated user's identifier from the JWT claims.
        /// </summary>
        /// <returns>The user identifier, or null if it is not available.</returns>
        private string? GetCurrentUserId()
        {
            return User.FindFirst("sub")?.Value
                ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
