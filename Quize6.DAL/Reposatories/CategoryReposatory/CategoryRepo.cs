using Microsoft.EntityFrameworkCore;
using Quize6.DAL.Contexts;
using Quize6.DAL.Models.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.DAL.Reposatories.CategoryReposatory
{
    public class CategoryRepo: ICategoryRepo
    {
        private readonly ApplicationContext _context;

        public CategoryRepo(ApplicationContext context) :base()
        {
            this._context = context;
        }
        public IEnumerable<Category> GetAll()
        { 
           return _context.Categories.ToList();
        
        }
        public int creation()
        {
            Category catg1=new Category()

            {
                Name="Toys"
            };
             _context.Categories.Add(catg1);
            //return _context.SaveChanges();

            Category catg2 = new Category()

            {
                Name = "Clothing"
            };
            _context.Categories.Add(catg2);
            //return _context.SaveChanges();

            Category catg3 = new Category()

            {
                Name = "Furniture"
            };
            _context.Categories.Add(catg3);
           // return _context.SaveChanges();

            Category catg4 = new Category()

            {
                Name = "Electronics"
            };
            _context.Categories.Add(catg4);
            // return _context.SaveChanges();
            return 0;
        }

        
    }
}
