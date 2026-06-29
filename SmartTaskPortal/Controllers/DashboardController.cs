using Microsoft.AspNetCore.Mvc;
using SmartTaskPortal.Data;

namespace SmartTaskPortal.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalProjects = _context.Projects.Count();
            ViewBag.TotalTasks = _context.TaskItems.Count();
            ViewBag.TotalTeams = _context.Teams.Count();
            ViewBag.TotalNotifications = _context.Notifications.Count();
            ViewBag.TotalComments = _context.Comments.Count();

            return View();
        }
    }
}