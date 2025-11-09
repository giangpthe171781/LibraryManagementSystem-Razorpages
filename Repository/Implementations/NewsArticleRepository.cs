using BusinessObjects.Models;
using DataAccess.DAOs;
using Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Repository.Implementations
{
    public class NewsArticleRepository : Repository<NewsArticle>, INewsArticleRepository
    {
        public NewsArticleRepository(FUNewsManagementDbContext context) : base(context) { }

        public NewsArticle? GetNewsArticleById(string id)
        {
            return _dbSet.Include(n => n.Category)
                         .Include(n => n.CreatedBy)
                         .Include(n => n.UpdatedBy)
                         .Include(n => n.NewsTags)
                            .ThenInclude(nt => nt.Tag)
                         .FirstOrDefault(n => n.NewsArticleID == id);
        }

        public IEnumerable<NewsArticle> SearchNewsArticles(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAllNewsArticlesWithDetails();
            }
            return _dbSet.Include(n => n.Category)
                         .Include(n => n.CreatedBy)
                         .Include(n => n.UpdatedBy)
                         .Include(n => n.NewsTags)
                            .ThenInclude(nt => nt.Tag)
                         .Where(n => n.NewsTitle != null && n.NewsTitle.Contains(searchTerm) ||
                                     n.Headline.Contains(searchTerm) ||
                                     n.NewsContent != null && n.NewsContent.Contains(searchTerm) ||
                                     n.Category != null && n.Category.CategoryName.Contains(searchTerm) ||
                                     n.CreatedBy != null && n.CreatedBy.AccountName != null && n.CreatedBy.AccountName.Contains(searchTerm))
                         .ToList();
        }

        public IEnumerable<NewsArticle> GetNewsArticlesByCategoryId(short categoryId)
        {
            return _dbSet.Where(n => n.CategoryID == categoryId).ToList();
        }

        public IEnumerable<NewsArticle> GetNewsArticlesByCreatedById(short createdById)
        {
            return _dbSet.Include(n => n.Category)
                         .Include(n => n.NewsTags)
                            .ThenInclude(nt => nt.Tag)
                         .Where(n => n.CreatedByID == createdById)
                         .ToList();
        }

        public IEnumerable<NewsArticle> GetAllNewsArticlesWithDetails()
        {
            return _dbSet.Include(n => n.Category)
                         .Include(n => n.CreatedBy)
                         .Include(n => n.UpdatedBy)
                         .Include(n => n.NewsTags)
                            .ThenInclude(nt => nt.Tag)
                         .ToList();
        }
    }
}
