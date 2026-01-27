using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.repository
{
    public interface ICartRepository
    {
        Task<Cart> AddAsync(Cart Request);
        Task<List<Cart>> GetCartByUserIdAsync(string userId);
        Task<Cart?> GetCartItemAsync(string userId, int productId);
        Task<Cart> updateCartAsync(Cart cart);
        Task ClearCartAsync(string userId);



    }
}
