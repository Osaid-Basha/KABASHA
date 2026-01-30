using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.Service
{
    public interface IProductService
    {
        Task<ProductResponse> CreateProductAsync(ProductRequest Request);
        Task<List<ProductResponse>> GetAllProductsAdminAsync(string lang);
        Task<List<ProductUserResponse>> GetAllProductsUserAsync(string lang="en", int page = 1, int limit = 3, string? search = null, string? description = null);
        Task<ProductDetailsUser> GetUserDetails(string lang,int id);
    }
}
