namespace BazarAPI.Model
{
    public class LoginRequestuser
    {
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
    }
}
