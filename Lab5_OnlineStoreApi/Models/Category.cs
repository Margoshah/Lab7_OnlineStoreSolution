using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab5_OnlineStoreApi.Models;

[Table("Categories")]
public class Category
{
    [Key]
    [Column("category_id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    [Column("description")]
    public string? Description { get; set; }

    public List<Product> Products { get; set; } = new();
}
