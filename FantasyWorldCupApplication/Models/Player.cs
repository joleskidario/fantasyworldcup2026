using System.ComponentModel.DataAnnotations;

namespace FantasyWorldCupApplication.Models;

public class Player
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(30)]
    [Display(Name="First Name")]
    public string FirstName { get; set; }
    
    [Required]
    [MaxLength(30)]
    [Display(Name="Last Name")]
    public string LastName { get; set; }
    
    [Required]
    [Range(14,50)]
    public int Age { get; set; }
    
    [Display(Name="Market Value")]
    [Required]
    [Range(0, 200000000)]

    public double MarketValue { get; set; }
    
    [Display(Name="Jersey Number")]
    [Required]
    [Range(1, 99)]
    public int JerseyNumber { get; set; }

    [Required]
    public Position Position { get; set; }
    
    [Required]
    [Display(Name="Country")]
    public int CountryId { get; set; }
    
    public Country? Country { get; set; }

    public ICollection<PlayerPerformance> PlayerPerformances { get; set; } = new List<PlayerPerformance>();
    
    
    
}