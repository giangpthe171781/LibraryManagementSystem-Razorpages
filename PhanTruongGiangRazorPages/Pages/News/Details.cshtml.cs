using BusinessObjects.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service.Interfaces;

namespace StudentNameRazorPages.Pages.News
{
    public class DetailsModel : PageModel
    {
        private readonly INewsArticleService _newsArticleService;

        public DetailsModel(INewsArticleService newsArticleService)
        {
            _newsArticleService = newsArticleService;
        }

        public NewsArticle NewsArticle { get; set; } = default!;

        public IActionResult OnGet(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            NewsArticle = _newsArticleService.GetNewsArticleById(id);

            if (NewsArticle == null || NewsArticle.NewsStatus == false) // Only show active news
            {
                return NotFound();
            }
            return Page();
        }
    }
}
