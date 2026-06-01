namespace MockBankingApplication.Auth.Services
{
    public interface IUserService
    {
        Task<bool> RegisterUserAsync(string username, string password);
        Task<string?> LoginAsync(string username, string password);
    }
}
