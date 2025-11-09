using BusinessObjects.Models;

namespace Service.Interfaces
{
    public interface ICategoryService
    {
        IEnumerable<Category> GetAllCategories();
        Category? GetCategoryById(short id);
        void AddCategory(Category category);
        void UpdateCategory(Category category);
        bool DeleteCategory(short id); // Returns true if deleted, false if not (due to constraint)
        IEnumerable<Category> SearchCategories(string searchTerm);
    }
}
