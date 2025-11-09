using BusinessObjects.Models;
using DataAccess.DAOs;
using Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Repository.Implementations
{
    public class SystemAccountRepository : Repository<SystemAccount>, ISystemAccountRepository
    {
        public SystemAccountRepository(FUNewsManagementDbContext context) : base(context) { }

        public SystemAccount? GetAccountByEmail(string email)
        {
            return _dbSet.FirstOrDefault(a => a.AccountEmail == email);
        }

        public SystemAccount? GetAccountById(short id)
        {
            return _dbSet.Find(id);
        }

        public IEnumerable<SystemAccount> SearchAccounts(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAll();
            }
            return _dbSet.Where(a => a.AccountName != null && a.AccountName.Contains(searchTerm) ||
                                      a.AccountEmail != null && a.AccountEmail.Contains(searchTerm)).ToList();
        }
    }
}
