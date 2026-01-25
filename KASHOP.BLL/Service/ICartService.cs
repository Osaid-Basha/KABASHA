using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.Service
{
    public interface ICartService
    {
        Task<BaseResponse> AddToCart(string userId,AddToCartRequest request);
    }
}
