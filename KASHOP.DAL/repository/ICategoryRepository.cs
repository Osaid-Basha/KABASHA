using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.repository
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
        Task<Category> CreateAsync(Category Request);
         Task<Category> GetByIdAsync(int id);
        Task Delete(Category category);
        Task<Category?> UpdateAsync(Category Category);
    }
}
