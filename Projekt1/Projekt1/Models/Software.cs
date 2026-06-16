using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt1.Models;

[Table("Software")]
public class Software
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(300)]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(30)]
    public string CurrentVersion { get; set; } = string.Empty;
    
    [Required]
    public SoftwareCat Category { get; set; }
    
    [Required]
    public decimal Price { get; set; }

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

}