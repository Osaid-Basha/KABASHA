using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Models
{
    public class CategoryTrnslation
    {
       
      
        public int Id { get; set; }
        public string Name { get; set; }

        public string language { get; set; } = "en";
        public int CategoryId { get; set; }
        public Category category { get; set; }

    }
}
