using System.ComponentModel.DataAnnotations;

namespace Projekt1.DTOs;

public class CreateContractDto
{
    [Required]
    public int ClientId { get; set; }
    
    [Required]
    public int SoftwareId { get; set; }
    
    [Required]
    public string SoftwareVersion {get; set;} = string.Empty;
    
    [Required]
    [Range(3,30)]
    public int DaysToPay { get; set; }
    
    [Required]
    [Range(0,3)]
    public int AddSupportYears { get; set; }
}