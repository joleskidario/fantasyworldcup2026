using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FantasyWorldCupApplication.Models;

public class Country
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(30)]
    public string Name { get; set; }
    
    [Display(Name="Flag")]
    [Required]
    public string FlagImageUrl { get; set; }
    
    public ICollection<Player> Players { get; set; } = new List<Player>();
}