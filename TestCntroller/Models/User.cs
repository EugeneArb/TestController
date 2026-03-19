namespace TestCntroller.Models
{
    public sealed class User
    {
        public required int Id { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }
        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    }
    // Клас для реєстрації
    public class RegisterRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }

    // Клас для входу
    public class LoginRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }

    public class ErrorMessage
    {
        public required string Message { get; set; }
    }
}
