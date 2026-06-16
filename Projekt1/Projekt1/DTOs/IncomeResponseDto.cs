using System.ComponentModel.DataAnnotations;

namespace Projekt1.DTOs;

public class IncomeResponseDto
{
    [Required]
    public decimal TotalIncome { get; set; }
    [Required]
    public string Currency { get; set; } = string.Empty;
    public int? ProductId { get; set; }
    
    
}