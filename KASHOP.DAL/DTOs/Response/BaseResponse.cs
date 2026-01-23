using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.DTOs.Response
{
    public class BaseResponse
    {
        public string Massege { get; set; }
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
