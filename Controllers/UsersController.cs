using Azure.Core;
using BazarAPI.Interface;
using BazarAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace BazarAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // ---------------- REGISTER ----------------
        [HttpPost("register")]
        public async Task<IActionResult> Register(NewUserRegistration request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email) &&
                    string.IsNullOrWhiteSpace(request.Mobile))
                {
                    return BadRequest("Either Email or Mobile is required.");
                }

                var response = await _userRepository.RegisterNewUserAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpPost("SendOtpToMail")]
        public async Task<IActionResult> SendOtpEmail(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return BadRequest(" Email  is required.");
                }
                var data = await _userRepository.SendOtpEmail(email);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // ---------------- LOGIN ----------------
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestuser request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) &&
                string.IsNullOrWhiteSpace(request.Mobile))
            {
                return BadRequest("Email or Mobile is required.");
            }

            if (string.IsNullOrWhiteSpace(request.PasswordHash))
            {
                return BadRequest("PasswordHash is required.");
            }

            var response = await _userRepository.LoginAsync(request);
            return Ok(response);
        }


        // ---------------- VERIFY OTP ----------------
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpModel model)
        {
            var req = new ForgotPasswordRequestuser
            {
                Action = "VERIFY",
                Email = model.Email,
                Mobile = model.Mobile,
                OTP = model.OTP
            };

            return Ok(await _userRepository.ForgotPasswordAsync(req));
        }
     

        // ---------------- RESET PASSWORD ----------------
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordModel model)
        {
            var req = new ForgotPasswordRequestuser
            {
                Action = "RESET",
                Email = model.Email,
                Mobile = model.Mobile,
                OTP = model.OTP,
                NewPasswordHash = model.NewPasswordHash
            };

            return Ok(await _userRepository.ForgotPasswordAsync(req));
        }
    }
}
