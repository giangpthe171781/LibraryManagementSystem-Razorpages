using BusinessObjects.Models;
using System.Collections.Generic;

namespace Service.Interfaces
{
    public interface ITagService
    {
        IEnumerable<Tag> GetAllTags();
        Tag? GetTagById(int id);
        void AddTag(Tag tag);
        void UpdateTag(Tag tag);
        void DeleteTag(int id);
        IEnumerable<Tag> SearchTags(string searchTerm);
    }
}
