using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FantasyWorldCupApplication.Data;
using FantasyWorldCupApplication.Models;
using FantasyWorldCupApplication.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace FantasyWorldCupApplication.Controllers
{
    public class MatchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MatchController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Match
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Matches.Include(m => m.AwayTeam).Include(m => m.HomeTeam);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Match/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var match = await _context.Matches
                .Include(m => m.AwayTeam)
                .Include(m => m.HomeTeam).Include(m => m.PlayerPerformances).ThenInclude(p => p.Player)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (match == null)
            {
                return NotFound();
            }

            return View(match);
        }

        // GET: Match/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["AwayTeamId"] = new SelectList(_context.Countries, "Id", "Name");
            ViewData["HomeTeamId"] = new SelectList(_context.Countries, "Id", "Name");
            return View();
        }

        // POST: Match/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,HomeTeamId,AwayTeamId,MatchDate,HomeScore,AwayScore")] Match match)
        {
            if (match.HomeTeamId == match.AwayTeamId)
            {
                ModelState.AddModelError("", "Home and Away Teams must be different!");
            }
            if (ModelState.IsValid)
            {
                _context.Add(match);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(ManagePerformance), new { id = match.Id });
            }
            ViewData["AwayTeamId"] = new SelectList(_context.Countries, "Id", "Name", match.AwayTeamId);
            ViewData["HomeTeamId"] = new SelectList(_context.Countries, "Id", "Name", match.HomeTeamId);
            return View(match);
        }
        
        [Authorize(Roles = "Admin")]
        public IActionResult ManagePerformance(int id)
        {
            var match = _context.Matches.Include(t => t.HomeTeam).Include(t => t.AwayTeam).FirstOrDefault(m => m.Id == id);

            if (match == null)
            {
                return NotFound();
            }
            
            var players = _context.Players.Where(p => p.CountryId == match.HomeTeamId || p.CountryId == match.AwayTeamId).OrderBy(p => p.CountryId).ToList();

            var viewModel = new ManagePerformanceViewModel
            {
                Match = match
            };

            foreach (var player in players)
            {
                viewModel.PlayerPerformances.Add(new PlayerPerformance
                {
                    Player = player,
                    PlayerId = player.Id
                });
            }
            
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManagePerformance(ManagePerformanceViewModel model)
        {
            
            var match = _context.Matches.Include(m => m.HomeTeam).Include(m => m.AwayTeam).FirstOrDefault(m => m.Id == model.Match.Id);

            if (match == null)
            {
                return NotFound();
            }
            
            int homeGoals = 0;
            int awayGoals = 0;
            
            foreach (var performance in model.PlayerPerformances)
            {
                performance.Player = _context.Players.FirstOrDefault(p => p.Id == performance.PlayerId);

                if (performance.Player.CountryId == match.HomeTeamId)
                {
                    homeGoals += performance.Goals;
                    awayGoals += performance.OwnGoals;
                }
                
                else if (performance.Player.CountryId == match.AwayTeamId)
                {
                    awayGoals += performance.Goals;
                    homeGoals += performance.OwnGoals;
                }
            }

            if (homeGoals != match.HomeScore || awayGoals != match.AwayScore)
            {
                ModelState.AddModelError("", "Sum of Goals must match with the Scoreline!");
                
                match.HomeTeam = _context.Countries.FirstOrDefault(c => c.Id == match.HomeTeamId);
                match.AwayTeam = _context.Countries.FirstOrDefault(c => c.Id == match.AwayTeamId);
                
                model.Match = match;

                foreach (var performance in model.PlayerPerformances)
                {
                    performance.Player = _context.Players.Include(p => p.Country)
                        .FirstOrDefault(p => p.Id == performance.PlayerId);
                    
                }

                return View(model);

            }

            foreach (var performance in model.PlayerPerformances)
            {
                performance.MatchId = match.Id;
                
                performance.Points = CalculatePoints(performance);
                
                _context.PlayerPerformances.Add(performance);
            }
            await _context.SaveChangesAsync();

            var fantasyTeams = _context.FantasyTeams.Include(t => t.TeamPlayers).ThenInclude(tp => tp.Player)
                .ThenInclude(p => p.PlayerPerformances).ThenInclude(p => p.Match).ToList();

            foreach (var team in fantasyTeams)
            {
                team.TotalPoints = team.TeamPlayers.Sum(tp =>
                    _context.PlayerPerformances
                        .Where(pp => pp.PlayerId == tp.PlayerId && pp.Match.MatchDate >= team.DateCreated)
                        .Sum(pp => pp.Points));
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = match.Id });
        }
        
        // GET: Match/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var match = await _context.Matches.Include(m => m.HomeTeam).Include(m => m.AwayTeam).FirstOrDefaultAsync(m => m.Id == id);
            if (match == null)
            {
                return NotFound();
            }
            ViewData["AwayTeamId"] = new SelectList(_context.Countries, "Id", "Name", match.AwayTeamId);
            ViewData["HomeTeamId"] = new SelectList(_context.Countries, "Id", "Name", match.HomeTeamId);
            return View(match);
        }

        // POST: Match/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,HomeTeamId,AwayTeamId,MatchDate,HomeScore,AwayScore")] Match match)
        {
            if (id != match.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(match);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MatchExists(match.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AwayTeamId"] = new SelectList(_context.Countries, "Id", "Name", match.AwayTeamId);
            ViewData["HomeTeamId"] = new SelectList(_context.Countries, "Id", "Name", match.HomeTeamId);
            return View(match);
        }

        // GET: Match/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var match = await _context.Matches
                .Include(m => m.AwayTeam)
                .Include(m => m.HomeTeam)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (match == null)
            {
                return NotFound();
            }

            return View(match);
        }

        // POST: Match/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match != null)
            {
                _context.Matches.Remove(match);
                await _context.SaveChangesAsync();
            }
            
            var fantasyTeams = _context.FantasyTeams
                .Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.Player)
                .ThenInclude(p => p.PlayerPerformances)
                .ThenInclude(pp => pp.Match)
                .ToList();

            foreach (var team in fantasyTeams)
            {
                var points = team.TeamPlayers.Sum(tp =>
                    tp.Player.PlayerPerformances
                        .Where(pp => pp.Match != null)
                        .Sum(pp => pp.Points));

                Console.WriteLine($"TEAM = {team.Name}");
                Console.WriteLine($"POINTS = {points}");

                team.TotalPoints = points;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MatchExists(int id)
        {
            return _context.Matches.Any(e => e.Id == id);
        }
        
        private int CalculatePoints(PlayerPerformance performance)
        {
            int points = 0;

            if (performance.Player.Position == Position.Goalkeeper || performance.Player.Position == Position.Defender)
            {
                if (performance.CleanSheet)
                {
                    points += 4;
                }

                points += performance.Goals * 6;
            }
            
            else if (performance.Player.Position == Position.Midfielder)
            {
                if (performance.CleanSheet)
                {
                    points += 1;
                }

                points += performance.Goals * 5;
            }

            else
            {
                points += performance.Goals * 4;
            }

            points += performance.Assists * 3;
            points -= performance.YellowCards;
            points -= performance.RedCards * 2;
            points -= performance.OwnGoals * 2;
            
            if (performance.MinutesPlayed >= 60)
            {
                points += 2;
            }
            
            else if (performance.MinutesPlayed > 0)
            {
                points += 1;
            }
            
            return points;
        }
        
    }
}
