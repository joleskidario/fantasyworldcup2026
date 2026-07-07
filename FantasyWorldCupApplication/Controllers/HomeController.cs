using System.Diagnostics;
using FantasyWorldCupApplication.Data;
using Microsoft.AspNetCore.Mvc;
using FantasyWorldCupApplication.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FantasyWorldCupApplication.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<FantasyApplicationUser> _userManager;
    
    public HomeController(ApplicationDbContext context, UserManager<FantasyApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }
    
    public IActionResult Index()
    {
        if (User.IsInRole("Manager"))
        {
            var userId = _userManager.GetUserId(User);

            var team = _context.FantasyTeams.Include(t => t.League).FirstOrDefault(t => t.UserId == userId);
            
            ViewBag.TeamName = team?.Name ?? "No Team";
            ViewBag.LeagueName = team?.League?.Name ?? "No League";
            ViewBag.TotalPoints = team?.TotalPoints ?? 0;
        }
            ViewBag.CountryCount = _context.Countries.Count();
        ViewBag.PlayerCount = _context.Players.Count();
        ViewBag.MatchCount = _context.Matches.Count();
        ViewBag.LeagueCount = _context.Leagues.Count();
        ViewBag.FantasyTeamCount = _context.FantasyTeams.Count();
        
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}