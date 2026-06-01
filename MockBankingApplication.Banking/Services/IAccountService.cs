using MockBankingApplication.Banking.Models;

namespace MockBankingApplication.Banking.Services
{
    public interface IAccountService
    {
        Task<Account?> GetAccountByIdAsync(Guid id);
        Task<Account> CreateAccountAsync(string ownerName, decimal initialDeposit);
        Task<bool> TransferFundsAsync(Guid sourceAccountId, Guid destinationAccountId, decimal amount);
    }
}
