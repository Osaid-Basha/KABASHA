using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.Service
{
    public interface ICategoryService
    {
        Task<List<CategoryResponse>> GetAllCategoryAdminAsync(string lang);
        Task<List<CategoryUserResponse>> GetAllCategoryUserAsync(string lang);
        Task<CategoryResponse> CreateCategoryAsync(CategoryRequest Request);

        Task<BaseResponse> DeleteCategoryAsync(int id);
        Task<BaseResponse> UpdateCateoryAsync(int id, CategoryRequest request);
        Task<BaseResponse> ToggleStatusAsync(int id);
    }
}
