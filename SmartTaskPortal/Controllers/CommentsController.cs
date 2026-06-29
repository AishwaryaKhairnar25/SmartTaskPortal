using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartTaskPortal.Data;
using SmartTaskPortal.Models;

namespace SmartTaskPortal.Controllers
{
    public class CommentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Comments
        public async Task<IActionResult> Index()
        {
            var comments = await _context.Comments
                .Include(c => c.TaskItem)
                .ToListAsync();

            return View(comments);
        }

        // GET: Comments/Create
        public IActionResult Create()
        {
            ViewBag.TaskItemId = new SelectList(_context.TaskItems, "Id", "Title");
            return View();
        }

        // POST: Comments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Comment comment)
        {
            if (ModelState.IsValid)
            {
                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.TaskItemId = new SelectList(_context.TaskItems, "Id", "Title", comment.TaskItemId);
            return View(comment);
        }
    }
}