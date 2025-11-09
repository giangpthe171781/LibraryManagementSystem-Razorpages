using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Models
{
    public class NewsArticle
    {
        [Key]
        [StringLength(20, ErrorMessage = "News Article ID cannot exceed 20 characters.")]
        public string NewsArticleID { get; set; } = null!;

        [StringLength(400, ErrorMessage = "News Title cannot exceed 400 characters.")]
        public string? NewsTitle { get; set; }

        [Required(ErrorMessage = "Headline is required.")]
        [StringLength(150, ErrorMessage = "Headline cannot exceed 150 characters.")] // Đã sửa lỗi chính tả ở đây
        public string Headline { get; set; } = null!;

        public DateTime? CreatedDate { get; set; }

        [StringLength(4000, ErrorMessage = "News Content cannot exceed 4000 characters.")]
        public string? NewsContent { get; set; }

        [StringLength(400, ErrorMessage = "News Source cannot exceed 400 characters.")]
        public string? NewsSource { get; set; }

        public short? CategoryID { get; set; }

        public bool NewsStatus { get; set; } = false; // Vẫn giữ là bool (non-nullable)

        public short? CreatedByID { get; set; }

        public short? UpdatedByID { get; set; }

        public DateTime? ModifiedDate { get; set; }

        // Navigation properties
        [ForeignKey("CategoryID")]
        public virtual Category? Category { get; set; }

        [ForeignKey("CreatedByID")]
        public virtual SystemAccount? CreatedBy { get; set; }

        [ForeignKey("UpdatedByID")]
        public virtual SystemAccount? UpdatedBy { get; set; }

        public virtual ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();
    }
}
