using System.ComponentModel.DataAnnotations;

namespace Projekt1.DTOs;

public class CreateSubscriptionDto
{
    [Required]
    public int ClientId { get; set; }
    
    [Required]
    public int SoftwareId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(1,24)]
    public int RenewalPeriod { get; set; }
    
    [Required]
    public decimal PricePerPeriod { get; set; }
    
    
}