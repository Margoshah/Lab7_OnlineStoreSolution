using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab5_OnlineStoreApi.Models;

[Table("CustomerProfiles")]
public class CustomerProfile
{
    [Key]
    [Column("profile_id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("phone")]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    [Column("shipping_address")]
    public string ShippingAddress { get; set; } = string.Empty;

    [MaxLength(30)]
    [Column("loyalty_level")]
    public string LoyaltyLevel { get; set; } = "Standard";

    [Column("customer_id")]
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
}
