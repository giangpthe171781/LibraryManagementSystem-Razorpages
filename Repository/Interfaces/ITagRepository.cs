using BusinessObjects.Models;

namespace Repository.Interfaces
{
    public interface ITagRepository : IRepository<Tag>
    {
        // Add specific methods for Tag if needed
        Tag? GetTagById(int id);
        IEnumerable<Tag> SearchTags(string searchTerm);
    }
}
