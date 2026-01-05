using BazarAPI.Interface;
using BazarAPI.Model;
using BazarAPI.Response;
using Dapper;
using Microsoft.AspNetCore.Identity.Data;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;

namespace BazarAPI.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnection _db;
        private readonly IConfiguration _config;


        public UserRepository(IDbConnection db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<RegisterUserResponse> RegisterNewUserAsync(NewUserRegistration request)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Name", request.Name);
            parameters.Add("@Email", request.Email);
            parameters.Add("@Mobile", request.Mobile);
            parameters.Add("@Address", request.Address);
            parameters.Add("@Pincode", request.Pincode);
            parameters.Add("@PasswordHash", request.PasswordHash);

            var result = await _db.QuerySingleAsync<RegisterUserResponse>(
                "sp_RegisterNewUser",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        private string GenerateOtp()
        {
            var rng = new RNGCryptoServiceProvider();

            var bytes = new byte[4];

            rng.GetBytes(bytes);

            int otp = BitConverter.ToInt32(bytes, 0);

            return Math.Abs(otp % 1000000).ToString("D6");

        }
        private string GetEmailBody(string email, string otp) =>

         $"<html><body><h2>Welcome to BAZAR!</h2><p>Hi {email}, use the OTP below to verify your email:</p>"

         + $"<h3>{otp}</h3><p>Valid for 10 minutes.</p><p>Ignore this email if you didn't request verification.</p></body></html>";

       


        public async Task<LoginResponse> LoginAsync(LoginRequestuser request)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Email", request.Email);
            parameters.Add("@Mobile", request.Mobile);
            parameters.Add("@PasswordHash", request.PasswordHash);

            var result = await _db.QuerySingleAsync<LoginResponse>(
                "sp_Login",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequestuser request)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Action", request.Action);
            parameters.Add("@Email", request.Email);
            parameters.Add("@Mobile", request.Mobile);
            parameters.Add("@OTP", request.OTP);
            parameters.Add("@NewPasswordHash", request.NewPasswordHash);
            parameters.Add("@ResendLimitPerDay", 5);
            parameters.Add("@CooldownSeconds", 60);
            parameters.Add("@OtpLength", 6);
            parameters.Add("@OtpExpiryMinutes", 10);
            parameters.Add("@ReturnDevOTP", 1);

            return await _db.QuerySingleAsync<ForgotPasswordResponse>(
                "sp_ForgotPassword",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<ResponseOTP> SendOtpEmail(string email)
        {
            var response = new ResponseOTP();

            try
            {
                var otp = GenerateOtp();
                response.Email = email;
                response.OTP = otp;

                using var smtpClient = new SmtpClient(_config["Email:SmtpServer"])
                {
                    Port = Convert.ToInt32(_config["Email:Port"]),
                    Credentials = new NetworkCredential(_config["Email:Username"], _config["Email:Password"]),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_config["Email:Username"], "Bazar Support"),
                    Subject = "🔒 Verify Your Bazar Account",
                    Body = GetEmailBody(email, otp),
                    IsBodyHtml = true
                };

                mailMessage.To.Add(email);

                await smtpClient.SendMailAsync(mailMessage);

                return response;
            }
            catch (Exception ex)
            {
                // Return error inside response object
                return new ResponseOTP
                {
                    Email = email,
                    OTP = string.Empty,
                    // Error = ex.Message
                };
            }
        }
    }
}
