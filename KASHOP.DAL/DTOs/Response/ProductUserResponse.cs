using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.DTOs.Response
{
    public class ProductUserResponse
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public double Rating { get; set; }
        public string? MainImage { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string language { get; set; } 
       
    }
}
