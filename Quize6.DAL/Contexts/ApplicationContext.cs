using Microsoft.EntityFrameworkCore;
using Quize6.DAL.Models.Categories;
using Quize6.DAL.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.DAL.Contexts
{
    public class ApplicationContext:DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> OptionsBuilder):base(OptionsBuilder) 
        {
        
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);
        }
      public  DbSet<Product> products { get; set; }
     public   DbSet<Category> Categories { get; set; }
    }
}
