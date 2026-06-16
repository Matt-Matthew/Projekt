using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt1.Models;

[Table("Subscription")]
public class Subscription
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int ClientId { get; set; }

    [ForeignKey(nameof(ClientId))] 
    public Client Client { get; set; } = null!;
    
    [Required]
    public int SoftwareId { get; set; }
    [ForeignKey(nameof(SoftwareId))]
    public Software Software { get; set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [Range(1,24)]
    public int RenewalPeriod { get; set; }
    
    public decimal PricePerPeriod { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime CurrentPeriodEndDate { get; set; }
    
    public bool IsActive { get; set; }

    public ICollection<SubscriptionPayment> SubscriptionPayments { get; set; } = new List<SubscriptionPayment>();
    public ICollection<SubscriptionDiscount> SubscriptionDiscounts { get; set; } = new List<SubscriptionDiscount>();
}