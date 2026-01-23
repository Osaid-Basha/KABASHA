using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.DTOs.Response
{
    public class ProductResponse
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public double Rating { get; set; }
        public string? MainImage { get; set; }
        public string UserCreated { get; set; }
        public int CategoryId { get; set; }
        public List<ProductTrnslationResponse> ProductTrnslations { get; set; }
        public List<string> SubImages { get; set; }
    }
}
