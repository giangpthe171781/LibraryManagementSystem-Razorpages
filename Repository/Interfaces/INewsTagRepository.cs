using BusinessObjects.Models;

namespace Repository.Interfaces
{
    public interface INewsTagRepository : IRepository<NewsTag>
    {
        // Add specific methods for NewsTag if needed
        IEnumerable<NewsTag> GetNewsTagsByNewsArticleId(string newsArticleId);
        void DeleteNewsTagsByNewsArticleId(string newsArticleId);
    }
}
