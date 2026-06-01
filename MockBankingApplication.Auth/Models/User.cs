namespace MockBankingApplication.Auth.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Username { get; set; } = string.Empty;

        // In a real app, this will store a secure salted hash, never plain text!
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Customer"; // e.g., Customer, Admin
    }
}
