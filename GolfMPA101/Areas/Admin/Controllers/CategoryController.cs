using GolfMPA101.Contexts;
using Microsoft.AspNetCore.Mvc;

namespace GolfMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController(AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
           
            return View();
        }
    }
}
