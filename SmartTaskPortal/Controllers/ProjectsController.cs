using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartTaskPortal.Data;
using SmartTaskPortal.Models;

namespace SmartTaskPortal.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===========================
        // Project List + Search
        // ===========================
        public async Task<IActionResult> Index(string searchString)
        {
            var projects = from p in _context.Projects
                           select p;

            if (!string.IsNullOrEmpty(searchString))
            {
                projects = projects.Where(p =>
                    p.Name.Contains(searchString) ||
                    p.Description.Contains(searchString));
            }

            return View(await projects.ToListAsync());
        }

        // ===========================
        // Create Project
        // ===========================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Project project)
        {
            if (ModelState.IsValid)
            {
                _context.Projects.Add(project);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Project Added Successfully";

                return RedirectToAction(nameof(Index));
            }

            return View(project);
        }

        // ===========================
        // Project Details
        // ===========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var project = await _context.Projects.FindAsync(id);

            if (project == null)
                return NotFound();

            return View(project);
        }

        // ===========================
        // Edit Project
        // ===========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var project = await _context.Projects.FindAsync(id);

            if (project == null)
                return NotFound();

            return View(project);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Project project)
        {
            if (id != project.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(project);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Project Updated Successfully";

                return RedirectToAction(nameof(Index));
            }

            return View(project);
        }

        // ===========================
        // Delete Project
        // ===========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var project = await _context.Projects.FirstOrDefaultAsync(x => x.Id == id);

            if (project == null)
                return NotFound();

            return View(project);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Project Deleted Successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}