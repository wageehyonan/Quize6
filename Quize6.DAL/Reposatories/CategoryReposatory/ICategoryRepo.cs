using Microsoft.EntityFrameworkCore;
using Quize6.DAL.Models.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.DAL.Reposatories.CategoryReposatory
{
    public interface ICategoryRepo
    {
        public IEnumerable<Category> GetAll();
        public int creation();
    }
}
