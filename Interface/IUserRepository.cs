using BazarAPI.Model;
using BazarAPI.Response;

namespace BazarAPI.Interface
{
    public interface IUserRepository
    {
        Task<RegisterUserResponse> RegisterNewUserAsync(NewUserRegistration request);
        Task<LoginResponse> LoginAsync(LoginRequestuser request);
        Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequestuser request);
        Task<ResponseOTP> SendOtpEmail(string email);
    }
}
