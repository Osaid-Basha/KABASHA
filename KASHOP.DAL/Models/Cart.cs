using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Models
{
    [PrimaryKey(nameof(ProductId),nameof(UserId))]
    public class Cart
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int Count { get; set; }
    }
}
