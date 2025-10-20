using Quize6.BLL.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.BLL.Services.Product
{
    public interface IProductServices
    {


        public IEnumerable<ProductDto> GetAll();

        public ProductDetailsDto GetById(int id);

        public int Creation(ProductCreationDto dto);
        public int Edit(ProductUpdateDto dto);

        public int Delete(int id);


    }
}
