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
        Task<List<ProductResponse>> GetAllProductsAsync(string lang);
    }
}
