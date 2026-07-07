namespace FantasyWorldCupApplication.Models.ViewModels;

public class CreateFantasyTeamViewModel
{
    public FantasyTeam FantasyTeam { get; set; } = new FantasyTeam();
    public List<Player> Players { get; set; } = new List<Player>();
    public List<int> SelectedPlayerIds { get; set; } = new List<int>();
}