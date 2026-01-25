using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using KASHOP.DAL.repository;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;


namespace KASHOP.BLL.Service
{
    public class CartService: ICartService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICartRepository _cartRepository;

        public CartService(IProductRepository productRepository,ICartRepository cartRepository)
        {
            _productRepository = productRepository;
            _cartRepository = cartRepository;
        }

        public async Task<BaseResponse> AddToCart(string userId, AddToCartRequest request)
        {
            var productTask = await _productRepository.GetByIdAsync(request.ProductId);
            if (productTask == null)
            {
                return new BaseResponse
                {
                    Success = false,
                    Massege = "Product not found",
                    Errors = new List<string> { "The product with the given ID does not exist." }
                };
            }
            if(productTask.Quantity <= 0 || request.Count > productTask.Quantity)
            {
                return new BaseResponse
                {
                    Success = false,
                    Massege = "Insufficient product quantity",
                    Errors = new List<string> { "The requested quantity exceeds available stock." }
                };
            }
           
            var cartItem = request.Adapt<Cart>();
            cartItem.UserId = userId;

            await _cartRepository.AddAsync(cartItem);
            return new BaseResponse
            {
                Success = true,
                Massege = "Product added to cart successfully"
            };


        }
    }
}
