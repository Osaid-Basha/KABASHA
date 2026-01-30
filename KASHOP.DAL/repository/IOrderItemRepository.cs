using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.repository
{
    public interface IOrderItemRepository
    {
        Task CreateAsync(List<OrderItem> request);
    }
}
