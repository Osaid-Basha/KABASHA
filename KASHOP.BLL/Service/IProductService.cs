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
        Task<List<ProductUserResponse>> GetAllProductsUserAsync(string lang);
        Task<ProductDetailsUser> GetUserDetails(string lang,int id);
    }
}
