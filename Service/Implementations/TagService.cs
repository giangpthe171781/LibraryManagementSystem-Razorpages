using BusinessObjects.Models;
using Repository.Interfaces;
using Service.Interfaces;
using System.Collections.Generic;

namespace Service.Implementations
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public IEnumerable<Tag> GetAllTags()
        {
            return _tagRepository.GetAll();
        }

        public Tag? GetTagById(int id)
        {
            return _tagRepository.GetTagById(id);
        }

        public void AddTag(Tag tag)
        {
            _tagRepository.Add(tag);
            _tagRepository.Save();
        }

        public void UpdateTag(Tag tag)
        {
            _tagRepository.Update(tag);
            _tagRepository.Save();
        }

        public void DeleteTag(int id)
        {
            // In a real application, you might want to check if the tag is associated with any NewsArticles
            // before deleting, similar to CategoryService. For this assignment, we'll allow direct deletion.
            _tagRepository.Delete(id);
            _tagRepository.Save();
        }

        public IEnumerable<Tag> SearchTags(string searchTerm)
        {
            return _tagRepository.SearchTags(searchTerm);
        }
    }
}
