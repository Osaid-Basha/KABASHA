using Azure.Core;
using KASHOP.DAL.DATA;
using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Category> CreateAsync(Category Request)
        {

            await _context.AddAsync(Request);
            await _context.SaveChangesAsync();
            return Request;


        }

        public async  Task<List<Category>> GetAllAsync()
        {
            var Categories = _context.Categories.Include(c => c.CategoryTrnslations).Include(u=>u.User).ToList();
            return Categories;
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await _context.Categories.Include(c => c.CategoryTrnslations).FirstOrDefaultAsync(c => c.Id == id);

        }
        public async Task Delete(Category category)
        {
            _context.Categories.Remove(category);
            _context.SaveChangesAsync();
        }
        public async Task<Category?> UpdateAsync(Category Category)
        { 
            _context.Categories.Update(Category);
            await _context.SaveChangesAsync();
            return Category;
        } 
    }
}
