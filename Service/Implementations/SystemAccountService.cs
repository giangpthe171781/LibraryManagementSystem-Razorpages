using BusinessObjects.Models;
using Repository.Interfaces;
using Service.Interfaces;
using System.Linq;

namespace Service.Implementations
{
    public class SystemAccountService : ISystemAccountService
    {
        private readonly ISystemAccountRepository _accountRepository;
        private readonly INewsArticleRepository _newsArticleRepository;

        public SystemAccountService(ISystemAccountRepository accountRepository, INewsArticleRepository newsArticleRepository)
        {
            _accountRepository = accountRepository;
            _newsArticleRepository = newsArticleRepository;
        }

        public IEnumerable<SystemAccount> GetAllAccounts()
        {
            return _accountRepository.GetAll();
        }

        public SystemAccount? GetAccountById(short id)
        {
            return _accountRepository.GetAccountById(id);
        }

        public SystemAccount? GetAccountByEmail(string email)
        {
            return _accountRepository.GetAccountByEmail(email);
        }

        public SystemAccount? GetAccountByEmailAndPassword(string email, string password)
        {
            var account = _accountRepository.GetAccountByEmail(email);
            // So sánh mật khẩu trực tiếp (plaintext)
            return account != null && account.AccountPassword == password ? account : null;
        }

        public void AddAccount(SystemAccount account)
        {
            var existingIds = _accountRepository.GetAll().Select(a => a.AccountID).ToHashSet();
            short newId = 1;

            while (existingIds.Contains(newId))
            {
                newId++;
                if (newId >= short.MaxValue)
                {
                    throw new Exception("No available AccountID (short.MaxValue reached).");
                }
            }

            account.AccountID = newId;
            _accountRepository.Add(account);
            _accountRepository.Save();
        }


        public void UpdateAccount(SystemAccount account)
        {
            var existingAccount = _accountRepository.GetAccountById(account.AccountID);
            if (existingAccount == null)
            {
                throw new Exception("Account not found for update.");
            }

            existingAccount.AccountName = account.AccountName;
            existingAccount.AccountEmail = account.AccountEmail;
            existingAccount.AccountRole = account.AccountRole;

            // Mật khẩu được lưu dưới dạng plaintext nếu có thay đổi
            if (!string.IsNullOrEmpty(account.AccountPassword))
            {
                existingAccount.AccountPassword = account.AccountPassword;
            }

            _accountRepository.Update(existingAccount);
            _accountRepository.Save();
        }

        public void DeleteAccount(short id)
        {
            _accountRepository.Delete(id);
            _accountRepository.Save();
        }

        public IEnumerable<SystemAccount> SearchAccounts(string searchTerm)
        {
            return _accountRepository.SearchAccounts(searchTerm);
        }

        public IEnumerable<NewsArticleReportDto> GetNewsArticleReport(DateTime startDate, DateTime endDate)
        {
            var articles = _newsArticleRepository.GetAllNewsArticlesWithDetails()
                                                 .Where(na => na.CreatedDate >= startDate && na.CreatedDate <= endDate)
                                                 .ToList();

            var report = articles.GroupBy(na => na.Category)
                                 .Select(g => new NewsArticleReportDto
                                 {
                                     CategoryName = g.Key?.CategoryName ?? "Uncategorized",
                                     ActiveArticlesCount = g.Count(na => na.NewsStatus == true),
                                     InactiveArticlesCount = g.Count(na => na.NewsStatus == false),
                                     TotalArticlesCount = g.Count()
                                 })
                                 .OrderByDescending(dto => dto.TotalArticlesCount)
                                 .ToList();

            return report;
        }
    }
}
