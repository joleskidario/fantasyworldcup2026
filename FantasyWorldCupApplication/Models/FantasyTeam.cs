using System.ComponentModel.DataAnnotations;

namespace FantasyWorldCupApplication.Models;

public class FantasyTeam
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(30)]
    public string Name { get; set; }
    
    public int TotalPoints { get; set; }
    
    public string UserId { get; set; }
    public FantasyApplicationUser? User { get; set; }
    
    public DateTime DateCreated { get; set; }
    
    [Display(Name = "League")]
    public int LeagueId { get; set; }
    public League? League { get; set; }

    public ICollection<FantasyTeamPlayer> TeamPlayers { get; set; } = new List<FantasyTeamPlayer>();
    
}