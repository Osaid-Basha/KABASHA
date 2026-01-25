using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Models
{
    public class Product: BaseModel
    {
        public int Id { get; set; }
        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }
        public int Quantity { get; set; }
        public double Rating { get; set; }
        public string MainImage { get; set; }
        public int CategoryId { get; set; }
     
        public Category Category { get; set; }
        public List<ProductTrnslation> ProductTrnslations { get; set; }
        public List<ProductImage> SubImages { get; set; }
    }
}
