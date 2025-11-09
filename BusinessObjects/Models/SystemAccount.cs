using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Models
{
    public class SystemAccount
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Đảm bảo là None để phù hợp với DB schema của bạn
        public short AccountID { get; set; }

        [StringLength(100, ErrorMessage = "Account Name cannot exceed 100 characters.")]
        public string? AccountName { get; set; }

        [StringLength(70, ErrorMessage = "Account Email cannot exceed 70 characters.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        public string? AccountEmail { get; set; }

        public int? AccountRole { get; set; }

        [StringLength(70, ErrorMessage = "Account Password cannot exceed 70 characters.")]
        public string? AccountPassword { get; set; }

        // Navigation properties
        public virtual ICollection<NewsArticle> NewsArticlesCreated { get; set; } = new List<NewsArticle>();
        public virtual ICollection<NewsArticle> NewsArticlesUpdated { get; set; } = new List<NewsArticle>();
    }
}
