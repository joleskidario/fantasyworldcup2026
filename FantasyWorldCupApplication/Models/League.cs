using System.ComponentModel.DataAnnotations;

namespace FantasyWorldCupApplication.Models;

public class League
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }
    public ICollection<FantasyTeam> FantasyTeams { get; set; } = new List<FantasyTeam>();
}