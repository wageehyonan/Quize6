using Microsoft.AspNetCore.Mvc;

namespace Quize6.PL.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Creation()
        {
            return View();
        }
    }
}
