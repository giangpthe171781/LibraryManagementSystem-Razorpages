using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service;
using BusinessObjects.Models;
using PhanTruongGiangRazorPages.Extensions; // Updated using statement

namespace PhanTruongGiangRazorPages.Pages.Admin // Updated Namespace
{
    public class ReportsModel : PageModel
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;
        private readonly IAccountService _accountService;

        public ReportsModel(INewsArticleService newsArticleService, ICategoryService categoryService, IAccountService accountService)
        {
            _newsArticleService = newsArticleService;
            _categoryService = categoryService;
            _accountService = accountService;
        }

        public IEnumerable<object> NewsStatistics { get; set; } = new List<object>();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public IEnumerable<SystemAccount> Authors { get; set; } = new List<SystemAccount>();
        public IEnumerable<NewsArticle> RecentNews { get; set; } = new List<NewsArticle>();

        [BindProperty]
        public DateTime StartDate { get; set; } = DateTime.Now.AddMonths(-1);

        [BindProperty]
        public DateTime EndDate { get; set; } = DateTime.Now;

        public int TotalNews { get; set; }
        public int ActiveNews { get; set; }
        public int InactiveNews { get; set; }
        public int TotalCategories { get; set; }
        public int TotalAuthors { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check admin authorization directly
            if (!HttpContext.Session.IsAdmin())
            {
                return RedirectToPage("/Login");
            }

            await LoadReportDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!HttpContext.Session.IsAdmin())
            {
                return RedirectToPage("/Login");
            }

            await LoadReportDataAsync();
            return Page();
        }

        private async Task LoadReportDataAsync()
        {
            // Get statistics with proper sorting by total count descending
            var rawStatistics = await _newsArticleService.GetNewsStatisticsAsync(StartDate, EndDate);

            // Group and sort by total count descending as required
            var groupedStats = rawStatistics
                .Cast<dynamic>()
                .GroupBy(s => s.CategoryName ?? "Uncategorized")
                .Select(g => new
                {
                    CategoryName = g.Key,
                    ActiveCount = g.Where(s => s.Status == "Active").Sum(s => (int)s.Count),
                    InactiveCount = g.Where(s => s.Status == "Inactive").Sum(s => (int)s.Count)
                })
                .Select(s => new
                {
                    s.CategoryName,
                    s.ActiveCount,
                    s.InactiveCount,
                    TotalCount = s.ActiveCount + s.InactiveCount
                })
                .OrderByDescending(s => s.TotalCount) // Sort by total count descending as required
                .ToList();

            NewsStatistics = groupedStats;

            // Get all data for summary
            var allNews = await _newsArticleService.GetAllNewsArticlesAsync();
            Categories = await _categoryService.GetAllCategoriesAsync();
            Authors = await _accountService.GetAllAccountsAsync();

            // Filter news by date range for summary
            var filteredNews = allNews.Where(n => n.CreatedDate >= StartDate && n.CreatedDate <= EndDate);

            // Calculate totals
            TotalNews = filteredNews.Count();
            ActiveNews = filteredNews.Count(n => n.NewsStatus == true);
            InactiveNews = filteredNews.Count(n => n.NewsStatus == false);
            TotalCategories = Categories.Count();
            TotalAuthors = Authors.Count(a => a.AccountRole == 1); // Staff only

            // Get recent news
            RecentNews = allNews.OrderByDescending(n => n.CreatedDate).Take(10);
        }

        public async Task<IActionResult> OnGetExportAsync()
        {
            if (!HttpContext.Session.IsAdmin())
            {
                return RedirectToPage("/Login");
            }

            await LoadReportDataAsync();

            // Create CSV content with proper format as required
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Category Name,Active Articles,Inactive Articles,Total Articles");

            foreach (dynamic stat in NewsStatistics)
            {
                csv.AppendLine($"\"{stat.CategoryName}\",{stat.ActiveCount},{stat.InactiveCount},{stat.TotalCount}");
            }

            // Add total row
            csv.AppendLine($"\"TOTAL\",{ActiveNews},{InactiveNews},{TotalNews}");

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            var fileName = $"news-statistics-report-{StartDate:yyyyMMdd}-to-{EndDate:yyyyMMdd}.csv";

            return File(bytes, "text/csv", fileName);
        }
    }
}
