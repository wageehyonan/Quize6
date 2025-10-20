using Quize6.DAL.Models.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.BLL.Dtos.Products
{
    public class ProductCreationDto
    {
      //  public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quentity { get; set; }
        public int CatgId { get; set; }
       // public Category category { get; set; }
    }
}
