using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessLog.Data;
using FitnessLog.Models;

namespace FitnessLog.Controllers
{
    public class WorkoutController : Controller
    {
        private readonly FitnessContext _context;
        public WorkoutController(FitnessContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Workouts.ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Workout workout)
        {
            _context.Add(workout);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
