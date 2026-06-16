using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projekt1.Models;

[Table("Contract_Discount")]
[PrimaryKey(nameof(ContractId),nameof(DiscountId))]
public class ContractDiscount
{
    public int ContractId { get; set; }
    public int DiscountId { get; set; }

    [ForeignKey(nameof(ContractId))]
    public Contract Contract { get; set; } = null!;
    
    [ForeignKey(nameof(DiscountId))]
    public Discount Discount { get; set; } = null!;
}