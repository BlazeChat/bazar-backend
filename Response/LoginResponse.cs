namespace BazarAPI.Response
{
    public class LoginResponse
    {
        public int Success { get; set; }
        public string Message { get; set; }
        public int? UserId { get; set; }
    }
}
