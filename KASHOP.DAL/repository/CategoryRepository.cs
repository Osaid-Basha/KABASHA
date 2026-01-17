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
    public class CategoryRepository: ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Category Create(Category Request)
        {
            
            _context.Add(Request);
            _context.SaveChanges();
            return Request;


        }

        public List<Category> GetAll()
        {
            var Categories = _context.Categories.Include(c => c.CategoryTrnslations).ToList();
            return Categories;
        }
    }
}
