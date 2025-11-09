using BusinessObjects.Models;
using Repository.Interfaces;
using Service.Interfaces;
using System.Transactions; // For TransactionScope

namespace Service.Implementations
{
    public class NewsArticleService : INewsArticleService
    {
        private readonly INewsArticleRepository _newsArticleRepository;
        private readonly INewsTagRepository _newsTagRepository;
        private readonly ITagRepository _tagRepository; // To ensure tags exist or create them

        public NewsArticleService(INewsArticleRepository newsArticleRepository, INewsTagRepository newsTagRepository, ITagRepository tagRepository)
        {
            _newsArticleRepository = newsArticleRepository;
            _newsTagRepository = newsTagRepository;
            _tagRepository = tagRepository;
        }

        public IEnumerable<NewsArticle> GetAllNewsArticles()
        {
            return _newsArticleRepository.GetAllNewsArticlesWithDetails();
        }

        public NewsArticle? GetNewsArticleById(string id)
        {
            return _newsArticleRepository.GetNewsArticleById(id);
        }

        public void AddNewsArticle(NewsArticle newsArticle, List<int> tagIds)
        {
            using (var scope = new TransactionScope())
            {
                newsArticle.CreatedDate = DateTime.Now;
                newsArticle.ModifiedDate = DateTime.Now;
                _newsArticleRepository.Add(newsArticle);
                _newsArticleRepository.Save(); // Save NewsArticle first to get its ID if it were identity

                // Handle NewsTags
                foreach (var tagId in tagIds)
                {
                    // Ensure tag exists (or create if needed, though current DB schema implies pre-existing tags)
                    var tag = _tagRepository.GetTagById(tagId);
                    if (tag == null)
                    {
                        // Handle case where tag doesn't exist, e.g., throw error or create new tag
                        // For this assignment, assuming tags are pre-existing or managed separately.
                        // If tags can be created on the fly, add logic here.
                        continue;
                    }

                    _newsTagRepository.Add(new NewsTag { NewsArticleID = newsArticle.NewsArticleID, TagID = tagId });
                }
                _newsTagRepository.Save();
                scope.Complete();
            }
        }

        public void UpdateNewsArticle(NewsArticle newsArticle, List<int> tagIds)
        {
            using (var scope = new TransactionScope())
            {
                newsArticle.ModifiedDate = DateTime.Now;
                _newsArticleRepository.Update(newsArticle);

                // Remove existing NewsTags for this article
                _newsTagRepository.DeleteNewsTagsByNewsArticleId(newsArticle.NewsArticleID);
                _newsTagRepository.Save(); // Save changes for deletion

                // Add new NewsTags
                foreach (var tagId in tagIds)
                {
                    var tag = _tagRepository.GetTagById(tagId);
                    if (tag == null) continue; // Skip if tag doesn't exist

                    _newsTagRepository.Add(new NewsTag { NewsArticleID = newsArticle.NewsArticleID, TagID = tagId });
                }
                _newsTagRepository.Save();
                scope.Complete();
            }
        }

        public void DeleteNewsArticle(string id)
        {
            using (var scope = new TransactionScope())
            {
                // Delete associated NewsTags first
                _newsTagRepository.DeleteNewsTagsByNewsArticleId(id);
                _newsTagRepository.Save();

                // Then delete the NewsArticle
                _newsArticleRepository.Delete(id);
                _newsArticleRepository.Save();
                scope.Complete();
            }
        }

        public IEnumerable<NewsArticle> SearchNewsArticles(string searchTerm)
        {
            return _newsArticleRepository.SearchNewsArticles(searchTerm);
        }

        public IEnumerable<NewsArticle> GetNewsArticlesByCreatedById(short createdById)
        {
            return _newsArticleRepository.GetNewsArticlesByCreatedById(createdById);
        }

        public IEnumerable<NewsArticle> GetActiveNewsArticles()
        {
            return _newsArticleRepository.Find(n => n.NewsStatus == true);
        }
    }
}
