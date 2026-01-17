using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.DTOs.Response
{
    public class CategoryResponse
    {
  
      

        public Status Status { get; set; }

        public List<CategoryTrnslationResponse> CategoryTrnslations { get; set; }

      
    }
}
