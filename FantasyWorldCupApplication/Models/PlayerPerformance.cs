using System.ComponentModel.DataAnnotations;

namespace FantasyWorldCupApplication.Models;

public class PlayerPerformance
{
    public int Id { get; set; }
    
    public int MatchId { get; set; }
    public Match? Match { get; set; }
    
    public int PlayerId { get; set; }
    public Player? Player { get; set; }
    
    [Required]
    [Range(0, 10)]
    
    public int Goals { get; set; }

    [Required]
    [Range(0, 10)]
    public int Assists { get; set; }
   
    [Required]
    public bool CleanSheet { get; set; }
    
    [Required]
    [Range(0, 120)]
    public int MinutesPlayed { get; set; }
    
    [Required]
    [Range(0, 2)]
    public int YellowCards { get; set; }
    [Required]
    [Range(0, 1)]
    public int RedCards { get; set; }
    
    [Required]
    [Range(0, 10)]
    public int OwnGoals { get; set; }
    
    public int Points { get; set; }
}