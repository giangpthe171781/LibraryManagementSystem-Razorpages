using BusinessObjects.Models;

namespace Repository.Interfaces
{
    public interface INewsArticleRepository : IRepository<NewsArticle>
    {
        // Add specific methods for NewsArticle if needed
        NewsArticle? GetNewsArticleById(string id);
        IEnumerable<NewsArticle> SearchNewsArticles(string searchTerm);
        IEnumerable<NewsArticle> GetNewsArticlesByCategoryId(short categoryId);
        IEnumerable<NewsArticle> GetNewsArticlesByCreatedById(short createdById);
        IEnumerable<NewsArticle> GetAllNewsArticlesWithDetails(); // Includes Category, CreatedBy, Tags
    }
}
