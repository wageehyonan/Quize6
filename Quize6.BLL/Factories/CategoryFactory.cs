using Quize6.BLL.Dtos.Category;
using Quize6.BLL.Dtos.Products;
using Quize6.DAL.Models.Categories;
using Quize6.DAL.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.BLL.Factories
{
    public static class CategoryFactory
    {
        public static CategoryDto ToCategoryDto(this Category pro)
        {
            CategoryDto CatgDto = new CategoryDto()
            {
                Id = pro.Id,
                Name = pro.Name,


            };

            return CatgDto;
        }
    }
}
