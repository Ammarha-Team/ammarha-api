using ammarha.API.Common.Extensions;
using ammarha.Application.Features.Authentication.Commands.ClientGoogleSignIn;
using ammarha.Application.Features.Authentication.Commands.ConfirmEmail;
using ammarha.Application.Features.Authentication.Commands.ForgotPassword;
using ammarha.Application.Features.Authentication.Commands.Login;
using ammarha.Application.Features.Authentication.Commands.Logout;
using ammarha.Application.Features.Authentication.Commands.RefreshToken;
using ammarha.Application.Features.Authentication.Commands.RegisterClient;
using ammarha.Application.Features.Authentication.Commands.RegisterTechnician;
using ammarha.Application.Features.Authentication.Commands.ResendConfirmationEmail;
using ammarha.Application.Features.Authentication.Commands.ResetPassword;
using ammarha.Application.Features.Authentication.Commands.TechnicianGoogleSignIn;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ammarha.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthenticationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register-technician")]
        public async Task<IActionResult> RegisterTechnician([FromBody] RegisterTechnicianCommand command) =>
            (await _mediator.Send(command)).ToApiResponse();

        [HttpPost("register-client")]
        public async Task<IActionResult> RegisterClient([FromBody] RegisterClientCommand command) =>
            (await _mediator.Send(command)).ToApiResponse();

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
            => (await _mediator.Send(new ConfirmEmailCommand(userId, token))).ToApiResponse();

        [HttpPost("resend-confirmation-email")]
        public async Task<IActionResult> ResendConfirmationEmail([FromBody] ResendConfirmationEmailCommand command)
            => (await _mediator.Send(command)).ToApiResponse();

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess)
                SetRefreshTokenInCookie(result.Value.RefreshToken, result.Value.RefreshTokenExpiration);
            //Console.WriteLine("Refresh Token: " + result.Value.RefreshToken);
            return result.ToApiResponse();
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            var result = await _mediator.Send(new RefreshTokenCommand(refreshToken));

            if (result.IsSuccess)
                SetRefreshTokenInCookie(result.Value.RefreshToken, result.Value.RefreshTokenExpiration);

            return result.ToApiResponse();
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var result = await _mediator.Send(new LogoutCommand(Request.Cookies["refreshToken"]));

            if (result.IsSuccess)
                Response.Cookies.Delete("refreshToken");

            return result.ToApiResponse();
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command)
            => (await _mediator.Send(command)).ToApiResponse();

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command)
            => (await _mediator.Send(command)).ToApiResponse();

        [HttpPost("technician-sign-in-with-google")]
        public async Task<IActionResult> SignInWithGoogle([FromBody] TechnicianGoogleSignInCommand command)
            => (await _mediator.Send(command)).ToApiResponse();

        [HttpPost("client-sign-in-with-google")]
        public async Task<IActionResult> ClientSignInWithGoogle([FromBody] ClientGoogleSignInCommand command)
            => (await _mediator.Send(command)).ToApiResponse();


        private void SetRefreshTokenInCookie(string refreshToken, DateTime expires)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = expires.ToLocalTime(),
                SameSite = SameSiteMode.None,
                Secure = true
            };

            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }
    }
}
