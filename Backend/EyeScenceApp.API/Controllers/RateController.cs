
using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.DTOs.Rates;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Enums;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides API endpoints for managing digital content ratings.
    /// Supports retrieving ratings, creating and updating ratings,
    /// managing likes and dislikes, and deleting ratings.
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class RateController : ControllerBase
    {
        private readonly IRateService _rateService;

        /// <summary>
        /// Initializes a new instance of the <see cref="RateController"/> class.
        /// </summary>
        /// <param name="rateService">The service responsible for managing ratings.</param>
        public RateController(IRateService rateService)
        {
            _rateService = rateService;
        }

        /// <summary>
        /// Retrieves a rating by its unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the rating.</param>
        /// <returns>The requested rating.</returns>
        [HttpGet(Router.Rates.GetRateById)]
        [SwaggerOperation(
            Summary = "Get rating by ID",
            Description = "Retrieves a specific rating using its unique identifier.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRateById([FromRoute] Guid Id)
        {
            var response = await _rateService.GetRateByIdAsync(Id);

            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Retrieves all ratings submitted by a specific user.
        /// </summary>
        /// <returns>The collection of ratings submitted by the user.</returns>
        [HttpGet(Router.Rates.GetAllForUser)]
        [SwaggerOperation(
            Summary = "Get user's ratings",
            Description = "Retrieves all ratings submitted by a specific user.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllForUser()
        {
            var userId = GetCurrentUserId();
            if (userId.IsNullOrEmpty())
            {
                return Unauthorized();
            }
            var response = await _rateService.GetAllUserRatesAsync(userId);

            return Router.FinalResponse(response);
        }
        /// <summary>
        /// Retrieves the Rate and Reviews List of a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user whose Rate and Reviews List is requested.</param>
        /// <returns>The Rate and Reviews List of the specified user.</returns>
        [HttpGet(Router.Rates.GetByUserId)]
        [Authorize]
        [SwaggerOperation(
            Summary = "Get user's Rate and Reviews List",
            Description = "Retrieves the Rate and Reviews List of a specific user.")]
        [ProducesResponseType(typeof(IEnumerable<RateDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByUserId(string userId)
        {
            if (userId.IsNullOrEmpty())
                return BadRequest("User ID is required.");

            var response = await _rateService.GetRatesByUseridAsync(userId);

            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Retrieves all ratings associated with a specific digital content item.
        /// </summary>
        /// <param name="Id">The identifier of the digital content.</param>
        /// <returns>The collection of ratings for the specified content.</returns>
        [HttpGet(Router.Rates.GetRateByDigitalContentId)]
        [SwaggerOperation(
            Summary = "Get ratings by digital content",
            Description = "Retrieves all ratings associated with a specific movie, series, or other digital content.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRateByDigitalContentId([FromRoute] Guid Id)
        {
            var response = await _rateService.GetAllRatesOfDigitalContentAsync(Id);

            return Router.FinalResponse(response);
        }



        /// <summary>
        /// Creates a new rating.
        /// </summary>
        /// <param name="rateDto">The rating information to create.</param>
        /// <returns>An HTTP response indicating whether the rating was created successfully.</returns>
        [HttpPost(Router.Rates.CreateRate)]
        [SwaggerOperation(
            Summary = "Create a rating",
            Description = "Creates a new rating for digital content.")]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateRate([FromBody] float Value, string? Review, Guid DigitalContentId)
        {
            var userId = GetCurrentUserId();
            if (userId.IsNullOrEmpty())
            {
                return Unauthorized();
            }
            var rateDto = new CreateRateDTO
            {
                DigitalContentId = DigitalContentId,
                Review = Review,
                Value = Value,
                UserId = userId
            };
            var response = await _rateService.CreateRateAsync(rateDto);

            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Updates an existing rating.
        /// </summary>
        /// <param name="rateDto">The updated rating information.</param>
        /// <returns>An HTTP response indicating whether the rating was updated successfully.</returns>
        [HttpPut(Router.Rates.UpdateRate)]
        [SwaggerOperation(
            Summary = "Update a rating",
            Description = "Updates an existing rating with the provided information.")]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateRate([FromBody] UpdateRateDTO rateDto)
        {
            var userId = GetCurrentUserId();
            if (userId.IsNullOrEmpty())
            {
                return Unauthorized();
            }
            var response = await _rateService.UpdateRateAsync(rateDto, userId);

            return Router.FinalResponse(response);
        }

        /// <summary>
        /// React To Rate
        /// </summary>
        /// <param name="Id">The identifier of the rating.</param>
        /// <returns>An HTTP response indicating whether the like was recorded.</returns>
        [HttpPut(Router.Rates.React)]
        [SwaggerOperation(
            Summary = " React To a rating",
            Description = "React to a specific rating.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReactToRateAsync([FromRoute] Guid Id, [FromQuery] ReactionType reaction)
        {
            var userId = GetCurrentUserId();
            if (userId.IsNullOrEmpty())
            {
                return Unauthorized();
            }
            var Dto = new LikeRateDto
            {
                RateId = Id,
                Reaction = reaction,
                UserId = userId
            };
            var response = await _rateService.IncreamentRateLikeAsync(Dto);

            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Remove a React From Rate
        /// </summary>
        /// <param name="Id">The identifier of the rating.</param>
        /// <returns>An HTTP response indicating whether the like was recorded.</returns>
        [HttpPut(Router.Rates.DisReactRate)]
        [SwaggerOperation(
            Summary = "Remove a React From Rate",
            Description = "Remove a React From specific rating.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RemoveLikeRate([FromRoute] Guid Id)
        {
            var userId = GetCurrentUserId();
            if (userId.IsNullOrEmpty())
            {
                return Unauthorized();
            }
            var response = await _rateService.DecreamentRateLikeAsync(Id, userId);

            return Router.FinalResponse(response);
        }



        /// <summary>
        /// Deletes a rating by its unique identifier.
        /// </summary>
        /// <param name="Id">The identifier of the rating to delete.</param>
        /// <returns>An HTTP response indicating whether the rating was deleted successfully.</returns>
        [HttpDelete(Router.Rates.DeleteRate)]
        [SwaggerOperation(
            Summary = "Delete a rating",
            Description = "Deletes a specific rating using its unique identifier.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteRate([FromRoute] Guid Id)
        {
            var userId = GetCurrentUserId();
            if (userId.IsNullOrEmpty())
            {
                return Unauthorized();
            }
            var response = await _rateService.DeleteRateAsync(Id, userId);

            return Router.FinalResponse(response);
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
