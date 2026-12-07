using GymManagement.Data;
using GymManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext _context;

        public PlanController(GymDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var plans = _context.Plans.AsNoTracking().ToList();
            return View(plans);
        }

        public IActionResult Details(int id)
        {
            var plan = _context.Plans.AsNoTracking().FirstOrDefault(p => p.Id == id);
            if (plan == null)
                return NotFound();

            return View(plan);
        }

        public IActionResult Edit(int id)
        {
            var plan = _context.Plans.FirstOrDefault(p => p.Id == id);
            if (plan == null)
                return NotFound();

            return View(plan);
        }

        [HttpPost]
        public IActionResult Edit(Plan plan)
        {
            var planToUpdate = _context.Plans.FirstOrDefault(p => p.Id == plan.Id);
            if (planToUpdate == null)
                return NotFound();

            planToUpdate.Name = plan.Name;
            planToUpdate.Description = plan.Description;
            planToUpdate.DurationDays = plan.DurationDays;
            planToUpdate.Price = plan.Price;

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Activate(int id)
        {
            var plan = _context.Plans.FirstOrDefault(p => p.Id == id);
            if (plan == null)
                return NotFound();

            plan.IsActive = !plan.IsActive;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
