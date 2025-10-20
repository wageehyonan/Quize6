using Quize6.BLL.Dtos.Products;
using Quize6.DAL.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.BLL.Factories
{
    public static class ProductFactory
    {
        public static ProductDto ToProductDto (this Product pro)
        {
            ProductDto ProDto = new ProductDto()
            {
                Id = pro.Id,
                Name = pro.Name,
                

            };

            return ProDto;
        }

        public static ProductDetailsDto ToproductDetailDto(this Product pro)

        {
            ProductDetailsDto ProDetailDto = new ProductDetailsDto()
            {
                Id = pro.Id,
                Name = pro.Name,
                Price = pro.Price,
                Quentity = pro.Quentity,

            };

            return ProDetailDto;


        }
        public static Product ToCreation(this ProductCreationDto dto)
        {

            Product pro = new Product()
            {
                Name=dto.Name,
                Price=dto.Price,
                Quentity=dto.Quentity,
                CatgId=dto.CatgId,
            };
            return pro;
        }

        public static Product ToEdit(this ProductUpdateDto dto)
        {

            Product pro = new Product()
            {
                Id = dto.Id,
                Name = dto.Name,
                Price = dto.Price,
                Quentity = dto.Quentity,
                CatgId = dto.CatgId,
            };
            return pro;
        }

        
    }
}
