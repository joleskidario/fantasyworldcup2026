using System.ComponentModel.DataAnnotations;

namespace FantasyWorldCupApplication.Models;

public class Match
{
    public int Id { get; set; }
    
    [Required]
    [Display(Name = "Home Team")]
    public int HomeTeamId { get; set; }
    public Country? HomeTeam { get; set; }
    
    [Required]
    [Display(Name = "Away Team")]
    public int AwayTeamId { get; set; }
    public Country? AwayTeam { get; set; }
    
    [Required]
    public DateTime MatchDate { get; set; }
    
    [Required]
    [Range(0, 30)]
    public int HomeScore { get; set; }
    
    [Required]
    [Range(0, 30)]
    public int AwayScore { get; set; }
    
    public ICollection<PlayerPerformance> PlayerPerformances { get; set; } = new List<PlayerPerformance>();
    
}