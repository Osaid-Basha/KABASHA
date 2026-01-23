using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.NetworkInformation;
using System.Text;

namespace KASHOP.DAL.Models
{
    public class BaseModel
    {
        public int Id { get; set; }
        public Status status { get; set; }= Status.Active;
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public string?UpdatedBy { get; set; }
        public string CreatedBy { get; set; }

        [ForeignKey("CreatedBy")]
        public ApplicationUser User {  get; set; }

    }
}
