using System.ComponentModel.DataAnnotations;

namespace Projekt1.DTOs;

public class PaySubscriptionDto
{
    [Required]
    public int SubscriptionId { get; set; }
    [Required]
    public decimal Amount { get; set; }
    
}