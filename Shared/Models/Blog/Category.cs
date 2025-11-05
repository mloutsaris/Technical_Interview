using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shared.Models.Blog
{
    [Table("Category")]
    public partial class Category
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("status"), MaxLength(255)]
        public string Status { get; set; } = null!;

        [Column("user_created")]
        public Guid? UserCreated { get; set; }

        [Column("date_created")]
        public DateTimeOffset? DateCreated { get; set; }

        [Column("user_updated")]
        public Guid? UserUpdated { get; set; }

        [Column("date_updated")]
        public DateTimeOffset? DateUpdated { get; set; }

        [MaxLength(255)]
        public string? Slug { get; set; }

        public virtual ICollection<CategoryTranslation> CategoryTranslations { get; set; } = new List<CategoryTranslation>();
        public virtual ICollection<PostCategory> PostCategories { get; set; } = new List<PostCategory>();
    }
}
