using Microsoft.AspNetCore.Mvc.RazorPages;
using Service;
using BusinessObjects.Models;

namespace PhanTruongGiangRazorPages.Pages // Updated Namespace
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleService _newsArticleService;

        public IndexModel(INewsArticleService newsArticleService)
        {
            _newsArticleService = newsArticleService;
        }

        public IEnumerable<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();
        public string SearchTerm { get; set; } = string.Empty;

        public async Task OnGetAsync(string searchTerm = "")
        {
            SearchTerm = searchTerm;

            if (string.IsNullOrEmpty(searchTerm))
            {
                NewsArticles = await _newsArticleService.GetActiveNewsArticlesAsync();
            }
            else
            {
                var allResults = await _newsArticleService.SearchNewsArticlesAsync(searchTerm);
                NewsArticles = allResults.Where(n => n.NewsStatus == true);
            }
        }
    }
}
