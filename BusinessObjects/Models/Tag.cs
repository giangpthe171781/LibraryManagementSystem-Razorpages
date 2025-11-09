using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Models
{
    public class Tag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // TagID is not identity in DB
        public int TagID { get; set; }

        [StringLength(50, ErrorMessage = "Tag Name cannot exceed 50 characters.")]
        public string? TagName { get; set; }

        [StringLength(400, ErrorMessage = "Note cannot exceed 400 characters.")]
        public string? Note { get; set; }

        // Navigation properties
        public virtual ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();
    }
}
