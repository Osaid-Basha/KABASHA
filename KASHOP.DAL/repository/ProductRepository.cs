using KASHOP.DAL.DATA;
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
        public async Task<Product> AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;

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
