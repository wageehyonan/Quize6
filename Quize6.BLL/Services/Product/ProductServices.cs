using Microsoft.EntityFrameworkCore;
using Quize6.BLL.Dtos.Products;
using Quize6.BLL.Factories;
using Quize6.DAL.Models.Products;
using Quize6.DAL.Reposatories.ProductReposatory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.BLL.Services.Product
{
    public class ProductServices:IProductServices
    {
        private readonly IproductRepo _reposatory;

        public ProductServices(IproductRepo reposatory)
        {
            this._reposatory = reposatory;
        }

        public IEnumerable<ProductDto> GetAll()
        {
            var dto=_reposatory.GetAll();
            List<ProductDto> productsMapped = new List<ProductDto>();
            foreach(var item in dto)
            {
                productsMapped.Add(item.ToProductDto());
            }

            return productsMapped;
        }

        public ProductDetailsDto GetById(int id)
        {
            var pro = _reposatory.GetById(id);
            var result=pro.ToproductDetailDto();
            return result;

        }

        public int Creation(ProductCreationDto dto)
        {

            var pro = dto.ToCreation();
            return    _reposatory.Creation(pro);

          
        }

        public int Edit(ProductUpdateDto dto)
        {
            var pro=dto.ToEdit();
            return _reposatory.Edit(pro);
        }

        public int Delete(int id)
        {
            return _reposatory.Delete(id);
        }

    }
}
