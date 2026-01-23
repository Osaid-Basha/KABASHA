using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Models
{
    public class Category: BaseModel
    {
 
        public List<CategoryTrnslation> CategoryTrnslations { get; set; }
        public List<Product> Product { get; set; }
    }
}
