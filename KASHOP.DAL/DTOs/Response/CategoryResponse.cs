using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace KASHOP.DAL.DTOs.Response
{
    public class CategoryResponse
    {
  
      

        public int Id { get; set; }
       public string UserCreated { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Status status { get; set; }

        public List<CategoryTrnslationResponse> CategoryTrnslations { get; set; }

      
    }
}
