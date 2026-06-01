namespace MockBankingApplication.Banking.Models
{
    public class Account
    {
        // C# uses 'Guid' or 'int' for IDs. Guids are great for unique account numbers.
        public Guid Id { get; set; } = Guid.NewGuid();

        public string AccountNumber { get; set; } = string.Empty;

        public string OwnerName { get; set; } = string.Empty;

        // Always use 'decimal' for financial data to avoid floating-point rounding errors!
        public decimal Balance { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  
    }
}
