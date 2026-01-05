namespace BazarAPI.Model
{
    public class VerifyOtpModel
    {
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string OTP { get; set; } = string.Empty;
    }
}
