using EyeScenceApp.API.Helpers;
using EyeScenceApp.Application.DTOs.ApplicationUser;
using EyeScenceApp.Application.DTOs.Authentication;
using EyeScenceApp.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace EyeScenceApp.API.Controllers
{
    /// <summary>
    /// Provides authentication and account security endpoints.
    /// Supports user login, email confirmation, password recovery,
    /// password changes, and JWT refresh token operations.
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IUserService _userService;
        private readonly IWebHostEnvironment _environment;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthenticationController"/> class.
        /// </summary>
        /// <param name="authenticationService">
        /// The service responsible for authentication and account security operations.
        /// </param>
        /// <param name="userService">
        /// The service responsible for application user management.
        /// </param>
        public AuthenticationController(IAuthenticationService authenticationService, IUserService userService, IWebHostEnvironment environment)
        {
            _authenticationService = authenticationService;
            _userService = userService;
            _environment = environment;
        }


        /// <summary>
        /// Confirms a user's email address using an email confirmation token.
        /// </summary>
        /// <remarks>
        /// Returns an HTML page indicating whether email confirmation succeeded.
        /// </remarks>
        [HttpGet(Router.Authentication.ConfirmEmail)]
        [SwaggerOperation(
            Summary = "Confirm email address",
            Description = "Validates the email confirmation token and confirms the user's email address.")]
        [Produces("text/html")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailDTO dto)
        {
            var response = await _authenticationService.ConfirmEmailAsync(dto);

            string fileName = response.Succeeded
                                        ? "EmailConfirmed.html"
                                        : "EmailConfirmationFailed.html";

            string filePath = Path.Combine( _environment.ContentRootPath,"Pages",fileName);

            if (!System.IO.File.Exists(filePath))
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Email confirmation page not found.");
            }

            string html = await System.IO.File.ReadAllTextAsync(filePath);

            return Content(html, "text/html; charset=utf-8" , System.Text.Encoding.UTF8);
        }


        /// <summary>
        /// Authenticates a user using their login credentials.
        /// </summary>
        /// <remarks>
        /// Validates the supplied credentials and returns the authentication
        /// result, which may include access and refresh tokens.
        ///
        /// This endpoint is publicly accessible and does not require authentication.
        /// </remarks>
        /// <param name="dto">
        /// Contains the user's login credentials.
        /// </param>
        /// <returns>
        /// An HTTP response containing the authentication result.
        /// </returns>
        [HttpPost(Router.Authentication.Login)]
        [SwaggerOperation(
            Summary = "User login",
            Description = "Authenticates a user and returns the authentication result and tokens.")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login(
            [FromBody] LoginDTO dto)
        {
            var response = await _authenticationService.Login(dto);
            return Router.FinalResponse(response);
        }
        /// <summary>
        /// Authenticates a user using Facebook.
        /// Creates a new application account if no linked Facebook account exists.
        /// </summary>
        /// <param name="request">Facebook access token.</param>
        /// <returns>Application access and refresh tokens.</returns>
        [AllowAnonymous]
        [HttpPost(Router.Authentication.FacebookLogin)]
        [SwaggerOperation(
            Summary = "Facebook Login",
            Description = "Authenticates a user using Facebook and returns application JWT tokens."
        )]
        public async Task<IActionResult> FacebookLogin([FromBody] FacebookLoginDTO request)
        {
            var response = await _authenticationService.FacebookLoginAsync(request);

            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Sends a password reset verification code to the user's email address.
        /// </summary>
        /// <remarks>
        /// Initiates the password recovery process by requesting a reset code
        /// to be sent to the associated email address.
        /// </remarks>
        /// <param name="model">
        /// Contains the information required to identify the user
        /// requesting password recovery.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the reset code was successfully sent.
        /// </returns>
        [HttpPost(Router.Authentication.SendResetCode)]
        [SwaggerOperation(
            Summary = "Send password reset code -- Step 1 In Password Recovery Process",
            Description = "Sends a password reset verification code to the user's registered email address.")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SendResetCode(
            [FromBody] SendResetCodeCommandModel model)
        {
            var response = await _authenticationService.SendResetPasswordCode(model);
            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Resets a user's password using the password recovery information.
        /// </summary>
        /// <remarks>
        /// Completes the password recovery process by validating the supplied
        /// reset information and setting a new password.
        /// </remarks>
        /// <param name="dto">
        /// Contains the reset code, user identification information,
        /// and the new password.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the password was successfully reset.
        /// </returns>
        [HttpPost(Router.Authentication.ResetPassword)]
        [SwaggerOperation(
            Summary = "Reset password -- Step 3 In Password Recovery Process",
            Description = "Resets the user's password using the password recovery information.")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordDTO dto)
        {
            var response = await _authenticationService.ResetPassword(dto);
            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Verifies the password reset confirmation code.
        /// </summary>
        /// <remarks>
        /// Validates the verification code provided during the password
        /// recovery process.
        /// </remarks>
        /// <param name="dto">
        /// Contains the user's reset password confirmation information.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the confirmation code is valid.
        /// </returns>
        [HttpPost(Router.Authentication.ConfirmResetPasswordCode)]
        [SwaggerOperation(
            Summary = "Confirm password reset code -- Step 2 In Password Recovery Process",
            Description = "Validates the password reset verification code.")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ConfirmResetPassword(
            [FromBody] ConfirmResetPasswordCodeDTO dto)
        {
            var response = await _authenticationService.ConfirmResetPassword(dto);
            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Changes the password of the currently authenticated user.
        /// </summary>
        /// <remarks>
        /// Requires a valid JWT access token.
        ///
        /// The user must provide the required password information
        /// to complete the password change operation.
        /// </remarks>
        /// <param name="dto">
        /// Contains the current password and the new password.
        /// </param>
        /// <returns>
        /// An HTTP response indicating whether the password was successfully changed.
        /// </returns>
        [Authorize]
        [HttpPost(Router.Authentication.ChangePassword)]
        [SwaggerOperation(
            Summary = "Change user password",
            Description = "Changes the password of the currently authenticated user. Requires JWT authentication.")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordDTO dto)
        {
            var response = await _authenticationService.ChangePasswordAsync(dto);
            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Generates a new access token using a refresh token.
        /// </summary>
        /// <remarks>
        /// Validates the supplied refresh token and returns the refreshed
        /// authentication information.
        /// </remarks>
        /// <param name="dto">
        /// Contains the refresh token and associated token information.
        /// </param>
        /// <returns>
        /// An HTTP response containing the refreshed authentication result.
        /// </returns>
        [HttpPost(Router.Authentication.RefreshToken)]
        [SwaggerOperation(
            Summary = "Refresh authentication token",
            Description = "Generates a new access token using the supplied refresh token. Requires JWT authentication.")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RefreshToken(
            [FromBody] RefreshTokenCommandDTO dto)
        {
            var response = await _authenticationService.GetRefreshToken(dto);
            return Router.FinalResponse(response);
        }

        /// <summary>
        /// Logs out the currently authenticated user by revoking the supplied refresh token.
        /// </summary>
        /// <param name="request">The refresh token to revoke.</param>
        /// <returns>A response indicating whether logout was successful.</returns>
        [Authorize]
        [HttpPost(Router.Authentication.Logout)]
        [SwaggerOperation(
            Summary = "Logout",
            Description = "Revokes the current user's refresh token and terminates the refresh session."
        )]
        public async Task<IActionResult> Logout([FromBody] LogoutDTO request)
        {
            var response = await _authenticationService.LogoutAsync(request);
            return Router.FinalResponse(response);
        }

    }
}