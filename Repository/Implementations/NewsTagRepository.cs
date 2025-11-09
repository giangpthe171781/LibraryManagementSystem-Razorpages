using BusinessObjects.Models;
using DataAccess.DAOs;
using Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Repository.Implementations
{
    public class NewsTagRepository : Repository<NewsTag>, INewsTagRepository
    {
        public NewsTagRepository(FUNewsManagementDbContext context) : base(context) { }

        public IEnumerable<NewsTag> GetNewsTagsByNewsArticleId(string newsArticleId)
        {
            return _dbSet.Where(nt => nt.NewsArticleID == newsArticleId).ToList();
        }

        public void DeleteNewsTagsByNewsArticleId(string newsArticleId)
        {
            var newsTagsToDelete = _dbSet.Where(nt => nt.NewsArticleID == newsArticleId).ToList();
            _dbSet.RemoveRange(newsTagsToDelete);
        }
    }
}
