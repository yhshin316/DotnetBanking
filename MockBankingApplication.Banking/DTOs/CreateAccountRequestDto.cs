namespace MockBankingApplication.Banking.DTOs
{
    public class CreateAccountRequestDto
    {
        public string OwnerName { get; set; } = string.Empty;
        public decimal InitialDeposit { get; set; } // Renamed to clearly state intent
    }
}
