using Microsoft.AspNetCore.Mvc;

namespace GolfMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }
    }
}
