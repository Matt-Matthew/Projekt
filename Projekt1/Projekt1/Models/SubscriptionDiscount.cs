using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projekt1.Models;

[Table("Subscription_Discount")]
[PrimaryKey(nameof(SubscriptionId),nameof(DiscountId))]
public class SubscriptionDiscount
{
    public int SubscriptionId { get; set; }
    public int DiscountId { get; set; }

    [ForeignKey(nameof(SubscriptionId))]
    public Subscription Subscription { get; set; } = null!;
    
    [ForeignKey(nameof(DiscountId))]
    public Discount Discount { get; set; } = null!;
}