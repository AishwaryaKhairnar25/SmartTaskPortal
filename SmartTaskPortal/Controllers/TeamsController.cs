using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartTaskPortal.Data;
using SmartTaskPortal.Models;

namespace SmartTaskPortal.Controllers
{
    public class TeamsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TeamsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Team List + Search
        public async Task<IActionResult> Index(string searchString)
        {
            var teams = _context.Teams.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                teams = teams.Where(t =>
                    t.TeamName.Contains(searchString) ||
                    t.Description.Contains(searchString));
            }

            return View(await teams.ToListAsync());
        }

        // Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Team team)
        {
            if (ModelState.IsValid)
            {
                _context.Teams.Add(team);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(team);
        }

        // Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var team = await _context.Teams.FindAsync(id);

            if (team == null)
                return NotFound();

            return View(team);
        }

        // Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var team = await _context.Teams.FindAsync(id);

            if (team == null)
                return NotFound();

            return View(team);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Team team)
        {
            if (id != team.Id)
                return NotFound();

            _context.Update(team);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var team = await _context.Teams.FindAsync(id);

            if (team == null)
                return NotFound();

            return View(team);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var team = await _context.Teams.FindAsync(id);

            if (team != null)
            {
                _context.Teams.Remove(team);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}