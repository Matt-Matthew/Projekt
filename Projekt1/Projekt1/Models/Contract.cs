using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt1.Models;

[Table("Contract")]
public class Contract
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
    [MaxLength(50)]
    public string SoftwareVersion { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }
    public DateTime PaymentDeadline { get; set; }
    public DateTime UpdatesDate { get; set; }

    [Range(0,3)]
    public int AddSupportYears { get; set; }
    
    public decimal OriginalPrice { get; set; }
    public decimal PriceAfterDiscount { get; set; }
    public decimal FinalPrice { get; set; }
    
    public bool IsSigned { get; set; }
    public bool IsActive { get; set; }

    public ICollection<ContractPayment> Payments { get; set; } = new List<ContractPayment>();
    public ICollection<ContractDiscount> ContractDiscounts { get; set; } = new List<ContractDiscount>();
}