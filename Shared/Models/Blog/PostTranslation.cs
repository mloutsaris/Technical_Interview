using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Shared.Models.Blog;

[Table("Post_translations")]
public partial class PostTranslation
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("Post_id")]
    public Guid? PostId { get; set; }

    [Column("languages_code"), MaxLength(255)]
    public string? LanguagesCode { get; set; }

    [MaxLength(255)]
    public string? Title { get; set; }

    public string? Summary { get; set; }
    public string Content { get; set; } = null!;

    [ForeignKey("PostId")]
    public virtual Post? Post { get; set; }
}
