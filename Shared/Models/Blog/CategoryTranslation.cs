using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Shared.Models.Blog;

[Table("Category_translations")]
public partial class CategoryTranslation
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("Category_id")]
    public Guid? CategoryId { get; set; }

    [Column("languages_code"), MaxLength(255)]
    public string? LanguagesCode { get; set; }

    [MaxLength(255)]
    public string? Title { get; set; }

    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }
}
