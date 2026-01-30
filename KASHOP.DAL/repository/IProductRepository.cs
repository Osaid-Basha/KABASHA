using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.repository
{
    public interface IProductRepository
    {
        Task<Product> AddAsync(Product product);
        Task<List<Product>> GetAllAsync();
        Task<bool> DecreaseQuantitesAsync(List<(int productId, int quantity)> items);
        Task<Product> GetByIdAsync(int id);
        IQueryable<Product> Query();

    }
}
