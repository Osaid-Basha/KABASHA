using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.DTOs.Request
{
    public class ProductRequest
    {
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int Quantity { get; set; }
        public double Rating { get; set; }
        public IFormFile MainImage { get; set; }
        public int CategoryId { get; set; }
        public List<ProductTrnslationRequest> ProductTrnslations { get; set; }
        public List<IFormFile> SubImages { get; set; }
    }
}
