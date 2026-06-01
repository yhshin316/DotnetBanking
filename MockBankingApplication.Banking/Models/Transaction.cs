namespace MockBankingApplication.Banking.Models
{
    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid AccountId { get; set; } // Links this transaction to a specific Account

        public decimal Amount { get; set; }

        // We can use an Enum to track the type of transaction
        public TransactionType Type { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        Transfer
    }
}
