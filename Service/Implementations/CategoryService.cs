using BusinessObjects.Models;
using Repository.Interfaces;
using Service.Interfaces;

namespace Service.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly INewsArticleRepository _newsArticleRepository; // To check for related news articles

        public CategoryService(ICategoryRepository categoryRepository, INewsArticleRepository newsArticleRepository)
        {
            _categoryRepository = categoryRepository;
            _newsArticleRepository = newsArticleRepository;
        }

        public IEnumerable<Category> GetAllCategories()
        {
            return _categoryRepository.GetAll();
        }

        public Category? GetCategoryById(short id)
        {
            return _categoryRepository.GetCategoryById(id);
        }

        public void AddCategory(Category category)
        {
            _categoryRepository.Add(category);
            _categoryRepository.Save();
        }

        public void UpdateCategory(Category category)
        {
            var existing = _categoryRepository.GetCategoryById(category.CategoryID);
            if (existing == null)
                throw new Exception("Category not found");

            existing.CategoryName = category.CategoryName;
            existing.CategoryDesciption = category.CategoryDesciption;
            existing.ParentCategoryID = category.ParentCategoryID;
            existing.IsActive = category.IsActive;

            _categoryRepository.Save();
        }


        public bool DeleteCategory(short id)
        {
            // Check if any news articles are associated with this category
            var relatedNewsArticles = _newsArticleRepository.GetNewsArticlesByCategoryId(id);
            if (relatedNewsArticles != null && relatedNewsArticles.Any())
            {
                // Cannot delete if there are associated news articles
                return false;
            }

            _categoryRepository.Delete(id);
            _categoryRepository.Save();
            return true;
        }

        public IEnumerable<Category> SearchCategories(string searchTerm)
        {
            return _categoryRepository.SearchCategories(searchTerm);
        }
    }
}
