using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service.Interfaces;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.SignalR;
using StudentNameRazorPages.Hubs;

namespace StudentNameRazorPages.Pages.Staff.Categories
{
    [Authorize(Roles = "Staff")]
    public class IndexModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        private readonly IHubContext<NewsHub> _hubContext;

        public IndexModel(ICategoryService categoryService, IHubContext<NewsHub> hubContext)
        {
            _categoryService = categoryService;
            _hubContext = hubContext;
        }

        public IList<Category> Categories { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        [ValidateNever]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public Category Category { get; set; } = new();

        [TempData]
        public string StatusMessage { get; set; } = "";

        public void OnGet()
        {
            Categories = _categoryService.SearchCategories(SearchTerm).ToList();
        }

        public IActionResult OnPostSearch()
        {
            return RedirectToPage(new { SearchTerm = SearchTerm });
        }

        public async Task<IActionResult> OnPostDelete(short id)
        {
            try
            {
                bool deleted = _categoryService.DeleteCategory(id);
                StatusMessage = deleted
                    ? "Category deleted successfully."
                    : "Error: Cannot delete category as it is associated with existing news articles.";

                if (deleted)
                {
                    await _hubContext.Clients.All.SendAsync("ReceiveCategoryDeleted", id);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error deleting category: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCreate()
        {
            Categories = _categoryService.GetAllCategories().ToList(); // Reload for dropdown
            if (!ModelState.IsValid)
            {
                var errorMessages = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                StatusMessage = "Error: " + string.Join(" | ", errorMessages);
                return Page(); // return Page to preserve validation
            }

            try
            {
                if (Category.ParentCategoryID == 0)
                    Category.ParentCategoryID = null;

                _categoryService.AddCategory(Category); // Không gán, chỉ gọi

                StatusMessage = "Category created successfully.";

                var categoryDto = new
                {
                    Category.CategoryID,
                    Category.CategoryName,
                    Category.CategoryDesciption,
                    Category.ParentCategoryID,
                    Category.IsActive
                };

                await _hubContext.Clients.All.SendAsync("ReceiveCategoryAdded", categoryDto);

                return RedirectToPage();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error creating category: {ex.Message}";
                return Page();
            }

        }


        public async Task<IActionResult> OnPostEdit()
        {
            Categories = _categoryService.GetAllCategories().ToList(); // Reload for dropdown
            if (!ModelState.IsValid)
            {
                var errorMessages = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                StatusMessage = "Error: " + string.Join(" | ", errorMessages);
                return Page(); // return Page to preserve validation
            }

            try
            {
                _categoryService.UpdateCategory(Category);
                StatusMessage = "Category updated successfully.";
                await _hubContext.Clients.All.SendAsync("ReceiveCategoryUpdated", Category);
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error updating category: {ex.Message}";
                return Page();
            }
        }
    }
}
