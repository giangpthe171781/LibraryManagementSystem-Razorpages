using BusinessObjects.Models;

namespace Service.Interfaces
{
    public interface INewsArticleService
    {
        IEnumerable<NewsArticle> GetAllNewsArticles();
        NewsArticle? GetNewsArticleById(string id);
        void AddNewsArticle(NewsArticle newsArticle, List<int> tagIds);
        void UpdateNewsArticle(NewsArticle newsArticle, List<int> tagIds);
        void DeleteNewsArticle(string id);
        IEnumerable<NewsArticle> SearchNewsArticles(string searchTerm);
        IEnumerable<NewsArticle> GetNewsArticlesByCreatedById(short createdById);
        IEnumerable<NewsArticle> GetActiveNewsArticles(); // For Lecturer/Public view
    }
}
