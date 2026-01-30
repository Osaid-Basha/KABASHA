using KASHOP.DAL.DATA;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public IQueryable<Product> Query()
        {
            return _context.Products.Include(p=>p.ProductTrnslations).AsQueryable();

        }
        public async Task<Product> AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;

        }

        public async Task<bool> DecreaseQuantitesAsync(List<(int productId, int quantity)> items)
        {
            var productIds = items.Select(p=>p.productId).ToList();
            var products=await _context.Products.Where(p=> productIds.Contains(p.Id)).ToListAsync();
            foreach(var product in products)
            {
                var item = items.FirstOrDefault(p=> p.productId == product.Id);
                if (product.Quantity < item.quantity)
                {
                    return false;
                }
                product.Quantity -= item.quantity;

            }
           
            await _context.SaveChangesAsync();
           return true;
        }

     

        public async Task<List<Product>> GetAllAsync()
        {
            var Produc = _context.Products.Include(c => c.ProductTrnslations).Include(u => u.User).ToList();
            return  Produc;

        }

        public Task<Product> GetByIdAsync(int id)
        {

            var product=_context.Products
                .Include(c => c.ProductTrnslations)
                .Include(u => u.User)
                .FirstOrDefaultAsync(p => p.Id == id);
            return product;


        }
    }
}
