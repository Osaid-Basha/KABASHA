using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.Service
{
    public interface ICategoryService
    {
        List<CategoryResponse> GetAll();
        CategoryResponse Create(CategoryRequest Request);
    }
}
