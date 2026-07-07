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
using Microsoft.AspNetCore.Identity;

namespace FantasyWorldCupApplication.Controllers
{
    public class FantasyTeamController : Controller
    {
        private readonly UserManager<FantasyApplicationUser> _userManager;
        
        private readonly ApplicationDbContext _context;

        public FantasyTeamController(ApplicationDbContext context, UserManager<FantasyApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: FantasyTeam
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.FantasyTeams.Include(f => f.League).Include(f => f.User);
            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> MyTeam()
        {
            var userId = _userManager.GetUserId(User);
            
            var team = await _context.FantasyTeams.Include(t => t.League)
                .Include(t => t.User).Include(t => t.TeamPlayers)
                .ThenInclude(tp => tp.Player).ThenInclude(p => p.Country).Include(t => t.TeamPlayers).ThenInclude(p => p.Player).ThenInclude(p => p.PlayerPerformances).ThenInclude(pp => pp.Match).FirstOrDefaultAsync( t => t.UserId == userId);

            if (team == null)
            {
                return RedirectToAction(nameof(Create));
            }

            return View("Details", team);
        }

        // GET: FantasyTeam/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fantasyTeam = await _context.FantasyTeams
                .Include(f => f.League)
                .Include(f => f.User).Include(f => f.TeamPlayers).ThenInclude(tp => tp.Player).ThenInclude(p => p.Country).Include(ft => ft.TeamPlayers).ThenInclude(tp => tp.Player).ThenInclude(p => p.PlayerPerformances).ThenInclude(pp => pp.Match)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fantasyTeam == null)
            {
                return NotFound();
            }

            return View(fantasyTeam);
        }

        [Authorize(Roles = "Manager")]
        // GET: FantasyTeam/Create
        public IActionResult Create()
        {
            var model = new CreateFantasyTeamViewModel()
            {
                Players = _context.Players.Include(p => p.Country).OrderBy(p => p.Country.Name).ThenBy(p => p.Position)
                    .ToList()
            };
            
            ViewData["LeagueId"] = new SelectList(_context.Leagues, "Id", "Name");

            return View(model);
        }

        // POST: FantasyTeam/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager")]

        public async Task<IActionResult> Create(CreateFantasyTeamViewModel model)
        {
            
            var userId = _userManager.GetUserId(User);
            ModelState.Remove("FantasyTeam.UserId");
            
            model.FantasyTeam.UserId = userId;

            if (_context.FantasyTeams.Any(ft => ft.UserId == userId))
            {
                ModelState.AddModelError("", "You already have a Fantasy Team!");
            }
            
            if (model.SelectedPlayerIds == null || model.SelectedPlayerIds.Count != 11)
            {
                ModelState.AddModelError("", "Team must contain 11 players!");
            }

            int goalkeepers = 0;
            int defenders = 0;
            int midfielders = 0;
            int forwards = 0;

            foreach (var playerId in model.SelectedPlayerIds)
            {
                var player = _context.Players.FirstOrDefault(p => p.Id == playerId);

                if (player.Position == Position.Goalkeeper)
                {
                    goalkeepers++;
                }
                else if (player.Position == Position.Defender)
                {
                    defenders++;
                }
                else if (player.Position == Position.Midfielder)
                {
                    midfielders++;
                }
                else
                {
                    forwards++;
                }
            }

            if (goalkeepers != 1)
            {
                ModelState.AddModelError("", "Team must contain 1 goalkeeper!");
            }

            if (defenders != 3)
            {
                ModelState.AddModelError("", "Team must contain 3 defender!");
            }

            if (midfielders != 4)
            {
                ModelState.AddModelError("", "Team must contain 4 midfielders!");
            }

            if (forwards != 3)
            {
                ModelState.AddModelError("", "Team must contain 3 forwards!");
            }

            if (!ModelState.IsValid)
            {
                model.Players = _context.Players.Include(p => p.Country).OrderBy(p => p.Position)
                    .ThenBy(p => p.LastName).ToList();

                ViewData["LeagueId"] = new SelectList(_context.Leagues, "Id", "Name", model.FantasyTeam.LeagueId);

                return View(model);
            }
            
            model.FantasyTeam.DateCreated = DateTime.Now;

            _context.FantasyTeams.Add(model.FantasyTeam);
            await _context.SaveChangesAsync();
            

            foreach (var playerId in model.SelectedPlayerIds)
            {
                _context.FantasyTeamPlayers.Add(new FantasyTeamPlayer
                {
                    FantasyTeamId = model.FantasyTeam.Id,
                    PlayerId = playerId
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = model.FantasyTeam.Id });

        }

        // GET: FantasyTeam/Edit/5
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fantasyTeam = await _context.FantasyTeams.FindAsync(id);
            if (fantasyTeam == null)
            {
                return NotFound();
            }
            ViewData["LeagueId"] = new SelectList(_context.Leagues, "Id", "Name", fantasyTeam.LeagueId);
            ViewData["UserId"] = new SelectList(_context.Set<FantasyApplicationUser>(), "Id", "Id", fantasyTeam.UserId);
            return View(fantasyTeam);
        }

        // POST: FantasyTeam/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,TotalPoints,UserId,LeagueId")] FantasyTeam fantasyTeam)
        {
            if (id != fantasyTeam.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fantasyTeam);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FantasyTeamExists(fantasyTeam.Id))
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
            ViewData["LeagueId"] = new SelectList(_context.Leagues, "Id", "Name", fantasyTeam.LeagueId);
            ViewData["UserId"] = new SelectList(_context.Set<FantasyApplicationUser>(), "Id", "Id", fantasyTeam.UserId);
            return View(fantasyTeam);
        }

        // GET: FantasyTeam/Delete/5
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fantasyTeam = await _context.FantasyTeams
                .Include(f => f.League)
                .Include(f => f.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fantasyTeam == null)
            {
                return NotFound();
            }

            return View(fantasyTeam);
        }

        // POST: FantasyTeam/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fantasyTeam = await _context.FantasyTeams.FindAsync(id);
            if (fantasyTeam != null)
            {
                _context.FantasyTeams.Remove(fantasyTeam);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FantasyTeamExists(int id)
        {
            return _context.FantasyTeams.Any(e => e.Id == id);
        }
    }
}
