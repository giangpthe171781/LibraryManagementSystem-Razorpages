using BusinessObjects.Models;
using DataAccess.DAOs;
using Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Repository.Implementations
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(FUNewsManagementDbContext context) : base(context) { }

        public Category? GetCategoryById(short id)
        {
            return _dbSet.Find(id);
        }

        public IEnumerable<Category> SearchCategories(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAll();
            }
            return _dbSet.Where(c => c.CategoryName.Contains(searchTerm) ||
                                      c.CategoryDesciption.Contains(searchTerm)).ToList();
        }
    }
}
