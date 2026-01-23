using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.DTOs.Response
{
    public class ProductTrnslationResponse
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public string language { get; set; }= "en";

    }
}
