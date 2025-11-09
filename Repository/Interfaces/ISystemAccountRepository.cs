using BusinessObjects.Models;

namespace Repository.Interfaces
{
    public interface ISystemAccountRepository : IRepository<SystemAccount>
    {
        // Add specific methods for SystemAccount if needed
        SystemAccount? GetAccountByEmail(string email);
        SystemAccount? GetAccountById(short id);
        IEnumerable<SystemAccount> SearchAccounts(string searchTerm);
    }
}
