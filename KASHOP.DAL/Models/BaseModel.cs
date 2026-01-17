using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace KASHOP.DAL.Models
{
    public class BaseModel
    {
        public int Id { get; set; }
        public Status status { get; set; }= Status.Active;
        public DateTime CreatedAt { get; set; }= DateTime.Now;
    }
}
