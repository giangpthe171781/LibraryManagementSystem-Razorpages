using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service.Interfaces;

namespace StudentNameRazorPages.Pages
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleService _newsArticleService;

        public IndexModel(INewsArticleService newsArticleService)
        {
            _newsArticleService = newsArticleService;
        }

        public IList<NewsArticle> NewsArticles { get; set; } = default!;

        public void OnGet()
        {
            NewsArticles = _newsArticleService.GetActiveNewsArticles().ToList();
        }
    }
}
