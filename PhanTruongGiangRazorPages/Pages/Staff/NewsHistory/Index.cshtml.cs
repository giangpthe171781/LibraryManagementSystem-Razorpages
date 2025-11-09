using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims; // Required for ClaimTypes

namespace StudentNameRazorPages.Pages.Staff.NewsHistory
{
    [Authorize(Roles = "Staff")] // Ch? cho phép vai trò Staff truy c?p
    public class IndexModel : PageModel
    {
        private readonly INewsArticleService _newsArticleService;

        public IndexModel(INewsArticleService newsArticleService)
        {
            _newsArticleService = newsArticleService;
        }

        public IList<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();

        [TempData]
        public string StatusMessage { get; set; } = "";

        public void OnGet()
        {
            // L?y AccountID c?a ng??i dùng hi?n t?i t? Claims
            var accountIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (accountIdClaim != null && short.TryParse(accountIdClaim.Value, out short createdById))
            {
                NewsArticles = _newsArticleService.GetNewsArticlesByCreatedById(createdById).ToList();
            }
            else
            {
                StatusMessage = "Error: Could not retrieve your account ID.";
                NewsArticles = new List<NewsArticle>(); // ??m b?o NewsArticles không null
            }
        }
    }
}
