using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartTaskPortal.Data;
using SmartTaskPortal.Models;

namespace SmartTaskPortal.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NotificationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================
        // Notification List
        // ==========================
        public async Task<IActionResult> Index()
        {
            return View(await _context.Notifications.ToListAsync());
        }

        // ==========================
        // Create Notification (GET)
        // ==========================
        public IActionResult Create()
        {
            return View();
        }

        // ==========================
        // Create Notification (POST)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Notification notification)
        {
            if (ModelState.IsValid)
            {
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Notification Added Successfully";

                return RedirectToAction(nameof(Index));
            }

            return View(notification);
        }

        // ==========================
        // Details
        // ==========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var notification = await _context.Notifications.FindAsync(id);

            if (notification == null)
                return NotFound();

            return View(notification);
        }

        // ==========================
        // Edit (GET)
        // ==========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var notification = await _context.Notifications.FindAsync(id);

            if (notification == null)
                return NotFound();

            return View(notification);
        }

        // ==========================
        // Edit (POST)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Notification notification)
        {
            if (id != notification.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(notification);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Notification Updated Successfully";

                return RedirectToAction(nameof(Index));
            }

            return View(notification);
        }

        // ==========================
        // Delete (GET)
        // ==========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var notification = await _context.Notifications.FindAsync(id);

            if (notification == null)
                return NotFound();

            return View(notification);
        }

        // ==========================
        // Delete (POST)
        // ==========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);

            if (notification != null)
            {
                _context.Notifications.Remove(notification);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Notification Deleted Successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}