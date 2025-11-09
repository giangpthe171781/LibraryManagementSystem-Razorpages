using BusinessObjects.Models;

namespace Repository.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        // Add specific methods for Category if needed
        Category? GetCategoryById(short id);
        IEnumerable<Category> SearchCategories(string searchTerm);
    }
}
