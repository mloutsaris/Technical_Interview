using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Shared.Models.Blog;

[Table("Post_Category")]
public partial class PostCategory
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("Post_id")]
    public Guid? PostId { get; set; }

    [Column("Category_id")]
    public Guid? CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }

    [ForeignKey("PostId")]
    public virtual Post? Post { get; set; }
}
