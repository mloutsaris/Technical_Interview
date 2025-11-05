using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Shared.Models.Blog;

[Table("Post")]
public partial class Post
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

    public Guid? Image { get; set; }
    public int? Views { get; set; }
    public int? ReadDuration { get; set; }

    public virtual ICollection<PostCategory> PostCategories { get; set; } = new List<PostCategory>();
}
