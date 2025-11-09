using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service.Interfaces;
using Microsoft.AspNetCore.SignalR;
using StudentNameRazorPages.Hubs;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System; // Required for Guid
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StudentNameRazorPages.Pages.Staff.NewsArticles
{
    [Authorize(Roles = "Staff")]
    public class IndexModel : PageModel
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly IHubContext<NewsHub> _hubContext;

        public IndexModel(INewsArticleService newsArticleService, ICategoryService categoryService, ITagService tagService, IHubContext<NewsHub> hubContext)
        {
            _newsArticleService = newsArticleService;
            _categoryService = categoryService;
            _tagService = tagService;
            _hubContext = hubContext;
        }

        public IList<NewsArticle> NewsArticles { get; set; } = default!;
        public IList<Category> Categories { get; set; } = default!;
        public IList<Tag> Tags { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        [ValidateNever]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public NewsArticle NewsArticle { get; set; } = default!;

        [BindProperty]
        public List<int> SelectedTagIds { get; set; } = new List<int>();

        [TempData]
        public string StatusMessage { get; set; } = ""; // ?� s?a l?i c� ph�p ? ?�y

        public void OnGet()
        {
            LoadDependencies();
            NewsArticles = _newsArticleService.SearchNewsArticles(SearchTerm).ToList();
        }

        public IActionResult OnPostSearch()
        {
            return RedirectToPage(new { SearchTerm = SearchTerm });
        }

        public async Task<IActionResult> OnPostDelete(string id)
        {
            try
            {
                _newsArticleService.DeleteNewsArticle(id);
                StatusMessage = "News article deleted successfully.";
                await _hubContext.Clients.All.SendAsync("ReceiveNewsArticleDeleted", id);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error deleting news article: {ex.Message}";
            }
            return RedirectToPage();
        }

       public async Task<IActionResult> OnPostCreate()
{
        LoadDependencies();

    // Manually validate required fields if not handled by ModelState
    if (string.IsNullOrWhiteSpace(NewsArticle.Headline) || NewsArticle.CategoryID == null)
    {
        StatusMessage = "Error: Headline and Category are required.";
        return RedirectToPage();
    }

    try
    {
        // Generate a unique ID for NewsArticle
        NewsArticle.NewsArticleID = Guid.NewGuid().ToString("N").Substring(0, 20); // Generate a 20-char GUID

        var createdByIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (createdByIdClaim != null && short.TryParse(createdByIdClaim.Value, out short createdById))
        {
            NewsArticle.CreatedByID = createdById;
        }
        else
        {
            StatusMessage = "Error: Could not determine the creator's ID.";
            return RedirectToPage();
        }

        // Add article to database
        _newsArticleService.AddNewsArticle(NewsArticle, SelectedTagIds);

        // 🔧 Gửi dữ liệu đơn giản để tránh lỗi serialize
        var newsDto = new
        {
            NewsArticleID = NewsArticle.NewsArticleID,
            Headline = NewsArticle.Headline,
            CategoryID = NewsArticle.CategoryID,
            CreatedDate = NewsArticle.CreatedDate,
            CreatedByID = NewsArticle.CreatedByID
        };

        // 🔧 Gửi SignalR (và đảm bảo gửi xong)
        await _hubContext.Clients.All.SendAsync("ReceiveNewsArticleAdded", newsDto);
        await Task.Delay(100); // Cho SignalR hoàn tất việc gửi

        StatusMessage = "News article created successfully.";
        return RedirectToPage();
    }
    catch (Exception ex)
    {
        StatusMessage = $"Error creating news article: {ex.Message}";
        return RedirectToPage();
    }
}


        public async Task<IActionResult> OnPostEdit()
        {
            LoadDependencies();

            if (!ModelState.IsValid)
            {
                var errorMessages = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                StatusMessage = "Error: " + string.Join(" | ", errorMessages);
                return RedirectToPage();
            }

            try
            {
                // 🔹 Lấy bản gốc đang được tracking
                var existingArticle = _newsArticleService.GetNewsArticleById(NewsArticle.NewsArticleID);
                if (existingArticle == null)
                {
                    StatusMessage = "Error: News article not found.";
                    return RedirectToPage();
                }

                // 🔹 Cập nhật các trường được phép thay đổi
                existingArticle.Headline = NewsArticle.Headline;
                existingArticle.NewsTitle = NewsArticle.NewsTitle;
                existingArticle.NewsContent = NewsArticle.NewsContent;
                existingArticle.NewsSource = NewsArticle.NewsSource;
                existingArticle.CategoryID = NewsArticle.CategoryID;
                existingArticle.NewsStatus = NewsArticle.NewsStatus;
                existingArticle.ModifiedDate = DateTime.Now;

                // 🔹 Cập nhật người sửa
                var updatedByIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (updatedByIdClaim != null && short.TryParse(updatedByIdClaim.Value, out short updatedById))
                {
                    existingArticle.UpdatedByID = updatedById;
                }

                // 🔹 Gọi service update (truyền object đã được tracking)
                _newsArticleService.UpdateNewsArticle(existingArticle, SelectedTagIds);

                StatusMessage = "News article updated successfully.";

                // 🔹 Gửi SignalR (chỉ thông tin cần thiết)
                var updatedDto = new
                {
                    NewsArticleID = existingArticle.NewsArticleID,
                    Headline = existingArticle.Headline,
                    CategoryID = existingArticle.CategoryID,
                    UpdatedByID = existingArticle.UpdatedByID,
                    ModifiedDate = existingArticle.ModifiedDate,
                    NewsStatus = existingArticle.NewsStatus
                };

                await _hubContext.Clients.All.SendAsync("ReceiveNewsArticleUpdated", updatedDto);
                await Task.Delay(100);

                return RedirectToPage();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error updating news article: {ex.Message}";
                return RedirectToPage();
            }
        }



        private void LoadDependencies()
        {
            Categories = _categoryService.GetAllCategories().ToList();
            Tags = _tagService.GetAllTags().ToList();
        }
    }
}
