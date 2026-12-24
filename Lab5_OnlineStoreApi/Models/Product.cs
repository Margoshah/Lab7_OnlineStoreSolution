using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab5_OnlineStoreApi.Models;

[Table("Products")]
public class Product
{
    [Key]
    [Column("product_id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("price")]
    public decimal Price { get; set; }

    [Column("stock_quantity")]
    public int StockQuantity { get; set; }

    [Column("category_id")]
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public List<OrderItem> OrderItems { get; set; } = new();
}
