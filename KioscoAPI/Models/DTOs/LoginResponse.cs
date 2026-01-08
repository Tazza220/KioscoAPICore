namespace KioscoAPI.Models.DTOs
{
    public class LoginResponse
    {
        public string Token { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Role { get; set; } = null!;
        public DateTime Expiration { get; set; }
    }
}
