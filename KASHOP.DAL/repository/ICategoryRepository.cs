using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.repository
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        Category Create(Category Request);
    }
}
