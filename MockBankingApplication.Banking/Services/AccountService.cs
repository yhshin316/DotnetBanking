using MockBankingApplication.Banking.Data;
using MockBankingApplication.Banking.Models;

namespace MockBankingApplication.Banking.Services
{
    public class AccountService : IAccountService
    {
        private readonly BankDbContext _context;

        // 🌟 Dependency Injection: EF Core Context is passed automatically via Constructor
        public AccountService(BankDbContext context)
        {
            _context = context;
        }

        public async Task<Account?> GetAccountByIdAsync(Guid id)
        {
            return await _context.Accounts.FindAsync(id);
        }

        public async Task<Account> CreateAccountAsync(string ownerName, decimal initialDeposit)
        {
            var account = new Account
            {
                OwnerName = ownerName,
                Balance = initialDeposit,
                AccountNumber = "ACC-" + Random.Shared.Next(100000, 999999) // Simple random mock number
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync(); // Saves the record to your banking.db file
            return account;
        }

        public async Task<bool> TransferFundsAsync(Guid sourceAccountId, Guid destinationAccountId, decimal amount)
        {
            // Fetch both accounts from the database
            var source = await _context.Accounts.FindAsync(sourceAccountId);
            var destination = await _context.Accounts.FindAsync(destinationAccountId);

            if (source == null || destination == null || source.Balance < amount)
            {
                return false; // Transfer failed due to invalid accounts or insufficient funds
            }

            // Adjust balances
            source.Balance -= amount;
            destination.Balance += amount;

            // Log the transaction history records
            _context.Transactions.Add(new Transaction { AccountId = sourceAccountId, Amount = -amount, Type = TransactionType.Transfer, Description = $"Transfer to {destination.AccountNumber}" });
            _context.Transactions.Add(new Transaction { AccountId = destinationAccountId, Amount = amount, Type = TransactionType.Transfer, Description = $"Transfer from {source.AccountNumber}" });

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
