using Quize6.BLL.Dtos.Category;
using Quize6.BLL.Dtos.Products;
using Quize6.BLL.Factories;
using Quize6.DAL.Reposatories.CategoryReposatory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.BLL.Services.Category
{
    public class CategoryService:ICategoryService
    {
        private readonly ICategoryRepo _reposatory;

        public CategoryService(ICategoryRepo reposatory)
        {
            this._reposatory = reposatory;
        }

        public IEnumerable<CategoryDto> GetAll()
        {
            var dto = _reposatory.GetAll();
            List<CategoryDto> CategoryMapped = new List<CategoryDto>();
            foreach (var item in dto)
            {
                CategoryMapped.Add(item.ToCategoryDto());
            }

            return CategoryMapped;
        }
        public int Creation()
        {
            return _reposatory.creation();

        }
    }
}
