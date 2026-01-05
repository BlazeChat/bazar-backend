namespace BazarAPI.Model
{
    public class ForgotPasswordRequestuser
    {
        public string Action { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? OTP { get; set; }
        public string? NewPasswordHash { get; set; }
    }
}
