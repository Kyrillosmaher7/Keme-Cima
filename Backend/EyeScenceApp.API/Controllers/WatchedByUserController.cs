using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.WatcheByuser;
using EyeScenceApp.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides API endpoints for managing users' viewing history.
    /// Supports retrieving watched content, adding content to viewing history,
    /// and removing content from viewing history.
    /// </summary>
    [ApiController]
    [Authorize]
    [Produces("application/json")]

    public class WatchedByUserController : ControllerBase
    {
        private readonly IWatchedByUserService _watchedByUserService;

        /// <summary>
        /// Initializes a new instance of the <see cref="WatchedByUserController"/> class.
        /// </summary>
        /// <param name="watchedByUserService">
        /// The service responsible for managing users' viewing history.
        /// </param>
        public WatchedByUserController(IWatchedByUserService watchedByUserService)
        {
            _watchedByUserService = watchedByUserService;
        }

        /// <summary>
        /// Retrieves all digital content watched by the currently authenticated user.
        /// </summary>
        /// <remarks>
        /// Retrieves the user's complete viewing history, including
        /// movies, series, and other digital content.
        ///
        /// Requires JWT authentication. The user identifier is extracted
        /// from the authenticated user's claims.
        /// </remarks>
        /// <returns>
        /// An HTTP response containing the collection of watched digital content.
        /// </returns>
        [HttpGet(Router.WatchedByUser.GetAllForUser)]
        [SwaggerOperation(
            Summary = "Get user's viewing history",
            Description = "Retrieves all digital content watched by the currently authenticated user.")]
        [ProducesResponseType(typeof(IEnumerable<DigitalContentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllWatchedByUserAsync()
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var response = await _watchedByUserService.GetWatchedByUserAsync(userId);

            return Router.FinalResponse<IEnumerable<DigitalContentDTO>>(response);
        }
        /// <summary>
        /// Retrieves the watched history of a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user whose watched history is requested.</param>
        /// <returns>The watched history of the specified user.</returns>
        [HttpGet(Router.WatchedByUser.GetByUserId)]
        [Authorize]
        [SwaggerOperation(
            Summary = "Get user's watched history",
            Description = "Retrieves the watched history of a specific user.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByUserId(string userId)
        {
            if (userId.IsNullOrEmpty())
                return BadRequest("User ID is required.");

            var response = await _watchedByUserService.GetWatchedHistoryByUserIdAsync(userId);

            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Adds a digital content item to the currently authenticated user's viewing history.
        /// </summary>
        /// <remarks>
        /// Records a movie, series, or other digital content item
        /// in the user's viewing history.
        ///
        /// Requires JWT authentication.
        /// </remarks>
        /// <param name="digitalContentId">
        /// The unique identifier of the digital content to add to the viewing history.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the content was successfully added.
        /// </returns>
        [HttpPost(Router.WatchedByUser.AddToWatched)]
        [SwaggerOperation(
            Summary = "Add content to viewing history",
            Description = "Records a digital content item in the currently authenticated user's viewing history.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddToWatchedAsync(
            [FromRoute] Guid digitalContentId)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var Dto = new AddDigitalContentToUserWatchedListDTO
            {
                DigitalContentId = digitalContentId,
                UserId = userId
            };

            var response = await _watchedByUserService.AddToWatchedAsync(Dto);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Removes a digital content item from the currently authenticated user's viewing history.
        /// </summary>
        /// <param name="digitalContentId">
        /// The unique identifier of the digital content to remove from viewing history.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the content was successfully removed.
        /// </returns>
        [HttpDelete(Router.WatchedByUser.DeleteFromWatched)]
        [SwaggerOperation(
            Summary = "Remove content from viewing history",
            Description = "Removes a digital content item from the currently authenticated user's viewing history.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteFromWatchedAsync(
            [FromRoute] Guid Id)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var Dto = new DeleteDigitalContentFromUserWatchedListDTO
            {
                WatchedId = Id,
                UserId = userId
            };
            var response = await _watchedByUserService.DeleteFromWatchedAsync(Dto);

            return Router.FinalResponse<bool>(response);
        }

        /// <summary>
        /// Retrieves the identifier of the currently authenticated user.
        /// </summary>
        /// <returns>
        /// The user identifier from the JWT claims, or null if unavailable.
        /// </returns>
        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");
        }
    }
}