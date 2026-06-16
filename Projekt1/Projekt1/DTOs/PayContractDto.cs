using System.ComponentModel.DataAnnotations;

namespace Projekt1.DTOs;

public class PayContractDto
{
    [Required]
    public int ClientId { get; set; }
    [Required]
    public int ContractId { get; set; }
    [Required]
    public decimal Amount { get; set; }
}