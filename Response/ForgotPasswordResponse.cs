namespace BazarAPI.Response
{
    public class ForgotPasswordResponse
    {
        public int Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public int? OtpId { get; set; }
        public string? Dev_OTP_For_Testing { get; set; }
    }

}
