using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Models
{
    public class ProductTrnslation
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        public string language { get; set; } = "en";
        public int ProductId { get; set; }
        public Product Product { get; set; }

    }
}
