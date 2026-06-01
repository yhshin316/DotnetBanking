namespace MockBankingApplication.Banking.DTOs
{
    public class TransferRequestDto
    {
        public Guid SourceAccountId { get; set; }
        public Guid DestinationAccountId { get; set; }
        public decimal Amount { get; set; }
    }
}
