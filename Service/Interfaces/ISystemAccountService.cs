using BusinessObjects.Models;
using System.Collections.Generic;

namespace Service.Interfaces
{
    public interface ISystemAccountService
    {
        IEnumerable<SystemAccount> GetAllAccounts();
        SystemAccount? GetAccountById(short id);
        SystemAccount? GetAccountByEmail(string email); // <--- THÊM DÒNG NÀY
        SystemAccount? GetAccountByEmailAndPassword(string email, string password);
        void AddAccount(SystemAccount account);
        void UpdateAccount(SystemAccount account);
        void DeleteAccount(short id);
        IEnumerable<SystemAccount> SearchAccounts(string searchTerm);
        // For Admin Report
        IEnumerable<NewsArticleReportDto> GetNewsArticleReport(DateTime startDate, DateTime endDate);
    }

    // DTO for Admin Report
    public class NewsArticleReportDto
    {
        public string CategoryName { get; set; } = null!;
        public int ActiveArticlesCount { get; set; }
        public int InactiveArticlesCount { get; set; }
        public int TotalArticlesCount { get; set; }
    }
}
