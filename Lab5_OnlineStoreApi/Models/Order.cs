using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab5_OnlineStoreApi.Models;

[Table("Orders")]
public class Order
{
    [Key]
    [Column("order_id")]
    public int Id { get; set; }

    [Column("order_date")]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(40)]
    [Column("status")]
    public string Status { get; set; } = "New";

    [Column("customer_id")]
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public List<OrderItem> OrderItems { get; set; } = new();
}
