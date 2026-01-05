namespace BazarAPI.Model
{
    public class ResetPasswordModel
    {
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string OTP { get; set; } = string.Empty;
        public string NewPasswordHash { get; set; } = string.Empty;
    }
}
