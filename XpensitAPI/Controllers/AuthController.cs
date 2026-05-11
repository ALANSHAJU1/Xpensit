using Microsoft.AspNetCore.Mvc;
using XpensitAPI.DTOs;
using XpensitAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace XpensitAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var result = _authService.Register(dto);

            if (result == "Email already registered")
                return BadRequest(result);

            return Ok(result);
        }
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _authService.LoginWithDetails(dto);

            if (user == null)
                return Unauthorized("Invalid email or password");

            return Ok(new { token = user.Token, name = user.Name });
        }

        [Authorize]
        [HttpGet("secure")]
        public IActionResult Secure()
        {
            return Ok("You are authenticated");
        }

        [HttpPost("forgot-password")]
        public IActionResult ForgotPassword([FromBody] string email)
        {
            var result = _authService.ForgotPassword(email);

            if (result == "User not found")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("send-otp")]
        public IActionResult SendOtp([FromBody] string email)
        {
            var result = _authService.SendOtp(email);

            if (result == "User not found")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("verify-otp")]
        public IActionResult VerifyOtp(VerifyOtpDto dto)
        {
            var result = _authService.VerifyOtp(dto);

            if (result != "OTP verified")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("reset-password")]
        public IActionResult ResetPassword(ResetPasswordDto dto)
        {
            var result = _authService.ResetPassword(dto);

            if (result == "User not found")
                return BadRequest(result);

            return Ok(result);
        }
        [Authorize]
        [HttpPost("change-password")]
        public IActionResult ChangePassword(ChangePasswordDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var result = _authService.ChangePassword(userId, dto);

            if (result != "Password changed successfully")
                return BadRequest(result);

            return Ok(result);
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var user = _authService.GetProfile(userId);
            if (user == null) return NotFound("User not found");

            return Ok(new { name = user.Name, email = user.Email });
        }

        [Authorize]
        [HttpPost("update-profile")]
        public IActionResult UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var result = _authService.UpdateProfile(userId, dto.Name, dto.Email);

            if (result != "Profile updated successfully")
                return BadRequest(result);

            return Ok(result);
        }
    }
}