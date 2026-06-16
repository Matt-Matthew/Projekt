using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt1.Models;

[Table("Discount")]
public class Discount
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [Range(0, 100)]
    public decimal ValuePerc { get; set; }
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    public TypeOfDiscount Type { get; set; }
    
    public ICollection<ContractDiscount> ContractDiscounts { get; set; } = new List<ContractDiscount>();
    public ICollection<SubscriptionDiscount> SubscriptionDiscounts { get; set; } = new List<SubscriptionDiscount>();
}