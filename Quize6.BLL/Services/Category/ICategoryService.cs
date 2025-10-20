using Quize6.BLL.Dtos.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quize6.BLL.Services.Category
{
    public interface ICategoryService
    {

        public IEnumerable<CategoryDto> GetAll();
        public int Creation();
    }
}
