using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>Collects implicit feedback used by the recommendation system.</summary>
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class UserInteractionsController : ControllerBase
    {
        private readonly IRecommendationService _recommendations;

        public UserInteractionsController(IRecommendationService recommendations)
        {
            _recommendations = recommendations;
        }

        /// <summary>Records that the authenticated user opened a content page.</summary>
        [HttpPost(Router.DigitalContents.TrackClick)]
        [SwaggerOperation(Summary = "Track a content click")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> TrackClickAsync([FromRoute] Guid Id, CancellationToken cancellationToken)
        {
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            return await _recommendations.TrackClickAsync(userId, Id, cancellationToken)
                ? NoContent()
                : NotFound();
        }
    }
}
