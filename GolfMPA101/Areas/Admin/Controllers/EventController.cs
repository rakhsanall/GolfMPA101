using GolfMPA101.Contexts;
using GolfMPA101.Helpers;
using GolfMPA101.Models;
using GolfMPA101.ViewModels.Event;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GolfMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EventController(AppDbContext _context,IWebHostEnvironment _environment) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events.Include(x=>x.Category).ToListAsync();
            return View(events);
        }

        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(EventCreateVM model)
        {
            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var folderPath = Path.Combine(_environment.WebRootPath, "images");
            string uniqueName = await model.Image.FileUpload(folderPath);
            Event newEvent = new()
            {
                Title = model.Title,
                Description = model.Description,
                Price = model.Price,
                CategoryId = model.CategoryId,
                CreatedAt = DateOnly.FromDateTime(DateTime.Now),
                ImageUrl=uniqueName
            };
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

    }
}
