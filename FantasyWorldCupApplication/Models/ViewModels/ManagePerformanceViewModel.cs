namespace FantasyWorldCupApplication.Models.ViewModels;

public class ManagePerformanceViewModel
{
    public Match? Match { get; set; }
    public List<PlayerPerformance> PlayerPerformances { get; set; } = new List<PlayerPerformance>();
}