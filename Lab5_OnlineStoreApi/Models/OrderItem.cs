using System.ComponentModel.DataAnnotations.Schema;

namespace Lab5_OnlineStoreApi.Models;

[Table("OrderItems")]
public class OrderItem
{
    [Column("order_id")]
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    [Column("product_id")]
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("unit_price")]
    public decimal UnitPrice { get; set; }
}
