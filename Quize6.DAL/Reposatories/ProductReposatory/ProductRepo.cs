using Quize6.DAL.Contexts;
using Quize6.DAL.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.DAL.Reposatories.ProductReposatory
{
    public class ProductRepo: IproductRepo
    {
        private readonly ApplicationContext _context;

        public ProductRepo(ApplicationContext context)
        {
            this._context = context;
        }

        public IEnumerable<Product> GetAll()
        {
            var pro=_context.products.ToList();
            return pro;
        }

        public Product GetById(int id)
        {
            var pro=_context.products.Find(id);
            return pro;

        }

        public int Creation (Product pro)
        { 
            _context.products.Add(pro);
            return _context.SaveChanges();
        }

        public int Edit(Product pro)
        {
            _context.products.Update(pro);
            return _context.SaveChanges();
        }

        public int Delete(int id)
        {
            var result = _context.products.Find(id);
            _context.products.Remove(result);
            return _context.SaveChanges() ;

        }
    }
}
