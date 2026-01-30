using KASHOP.DAL.DATA;
using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.repository
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(List<OrderItem> request)
        {
            await _context.AddRangeAsync(request);
            await _context.SaveChangesAsync();
 
        }
    }
}
