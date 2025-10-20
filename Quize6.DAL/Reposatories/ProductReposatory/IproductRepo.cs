using Microsoft.EntityFrameworkCore;
using Quize6.DAL.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.DAL.Reposatories.ProductReposatory
{
    public interface IproductRepo
    {


        public IEnumerable<Product> GetAll();

        public Product GetById(int id);

        public int Creation(Product pro);

        public int Edit(Product pro);

        public int Delete(int id);

    }
}
