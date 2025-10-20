using Microsoft.AspNetCore.Mvc;
using Quize6.BLL.Services.Category;

namespace Quize6.PL.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _catgservice;

        public CategoryController(ICategoryService catgservice)
        {
            this._catgservice = catgservice;
        }

        public IActionResult Index()
        {
            var result = _catgservice.GetAll();
           
            return View(result);
        }
    }
}
