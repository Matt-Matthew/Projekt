using System.ComponentModel.DataAnnotations;

namespace Projekt1.DTOs;

public class CreateCompanyDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(150)]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(20)]
    public string KRS { get; set; } = string.Empty;
}