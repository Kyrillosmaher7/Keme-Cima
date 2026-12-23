using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.DTOs.ApplicationUser;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.Annotations;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides API endpoints for managing application user accounts.
    /// Supports retrieving users, retrieving administrators, registering,
    /// updating, and deleting user accounts.
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersController"/> class.
        /// </summary>
        /// <param name="userService">
        /// The service responsible for application user management operations.
        /// </param>
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Retrieves all registered application user accounts.
        /// </summary>
        /// <remarks>
        /// Returns the complete list of application users.
        /// </remarks>
        /// <returns>
        /// An HTTP response containing the list of application users.
        /// </returns>
        [HttpGet(Router.UserAccount.GetAllUsers)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Any, NoStore = false)]
        [ProducesResponseType(typeof(PaginatedResult<UserDTO>), StatusCodes.Status200OK)]

        // Hint: You can use the `GetAllUserAccounts` method to retrieve all registered application user accounts.
        public async Task<IActionResult> GetAllUserAccounts(int pageNumber = 1, int pageSize = 20)
        {
            var response = await _userService.GetAllApplicationUsersAsync(pageNumber, pageSize);
            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Retrieves all administrator accounts.
        /// </summary>
        /// <remarks>
        /// Returns the list of users who have administrator privileges.
        /// </remarks>
        /// <returns>
        /// An HTTP response containing the list of administrators.
        /// </returns>
        [HttpGet(Router.UserAccount.GetAllAdmins)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllAdmins()
        {
            var response = await _userService.GetAllAdmins();
            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Retrieves an application user account by its unique identifier.
        /// </summary>
        /// <param name="userId">
        /// The unique identifier of the user account.
        /// </param>
        /// <returns>
        /// An HTTP response containing the requested user account,
        /// or an appropriate error response if the user is not found.
        /// </returns>
        [HttpGet(Router.UserAccount.GetById)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUserAccountById([FromRoute] string userId)
        {
            var response = await _userService.GetApplicationUserByIdAsync(userId);
            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Registers a new application user account.
        /// </summary>
        /// <param name="dto">
        /// The data required to create a new application user.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the user account
        /// was successfully created.
        /// </returns>
        [HttpPost(Router.UserAccount.RegisterUser)]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegisterUserAccount([FromBody] CreateApplicationUserDTO dto)
        {
            var response = await _userService.AddApplicationUser(dto);
            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Updates an existing application user account.
        /// </summary>
        /// <param name="dto">
        /// The user identifier and updated account information.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the user account
        /// was successfully updated.
        /// </returns>
        [HttpPut(Router.UserAccount.UpdateUser)]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateUserAccount(
            [FromBody] UpdateUserDTO dto)
        {
            var response = await _userService.UpdateApplicationUserAsync(dto);
            return Router.FinalResponse(response);
        }
        /// <summary>
        /// Updates the privacy settings of the authenticated user.
        /// </summary>
        /// <param name="privacySettings">The user's privacy preferences.</param>
        /// <returns>The updated privacy settings.</returns>
        [Authorize]
        [HttpPut(Router.UserAccount.UpdatePrivacySettings)]
        [SwaggerOperation(
            Summary = "Update privacy settings",
            Description = "Updates the privacy settings of the currently authenticated user.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdatePrivacySettings([FromBody] PrivacySettingsDTO privacySettings)
        {
            var userId = GetCurrentUserId();

            if (userId.IsNullOrEmpty())
                return Unauthorized();

            var response = await _userService.UpdatePrivacySettingsAsync(userId, privacySettings);
            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Deletes an existing application user account.
        /// </summary>
        /// <param name="userId">
        /// The unique identifier of the user account to delete.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the account
        /// was successfully deleted.
        /// </returns>
        [HttpDelete(Router.UserAccount.DeleteUser)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteUserAccount(
            [FromRoute] string userId)
        {
            var response = await _userService.DeleteApplicationUserAsync(userId);
            return Router.FinalResponse(response);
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