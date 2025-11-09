using BusinessObjects.Models;
using DataAccess.DAOs;
using Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Repository.Implementations
{
    public class TagRepository : Repository<Tag>, ITagRepository
    {
        public TagRepository(FUNewsManagementDbContext context) : base(context) { }

        public Tag? GetTagById(int id)
        {
            return _dbSet.Find(id);
        }

        public IEnumerable<Tag> SearchTags(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAll();
            }
            return _dbSet.Where(t => t.TagName != null && t.TagName.Contains(searchTerm) ||
                                      t.Note != null && t.Note.Contains(searchTerm)).ToList();
        }
    }
}
