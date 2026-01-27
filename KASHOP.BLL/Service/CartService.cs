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
            var CartItemUser= await _cartRepository.GetCartItemAsync(userId,request.ProductId);
            if (CartItemUser is not null)
            {
                CartItemUser.Count += request.Count;
                await _cartRepository.updateCartAsync(CartItemUser);

            }
            else
            {
                var cartItem = request.Adapt<Cart>();
                cartItem.UserId = userId;
                await _cartRepository.AddAsync(cartItem);

            }


            
            return new BaseResponse
            {
                Success = true,
                Massege = "Product added to cart successfully"
            };


        }

        public async Task<CartSummaryResponse> GetCartSummaryAsync(string userId, string lang = "en")
        {
            var cartItems = await _cartRepository.GetCartByUserIdAsync(userId);
            var cartResponseItems = cartItems.Adapt<CartResponse>();
            var item = cartItems.Select(c => new CartResponse
            {
                ProductId = c.ProductId,
                ProductName = c.Product.ProductTrnslations.FirstOrDefault(c => c.language == lang)?.Name ?? c.Product.ProductTrnslations.FirstOrDefault(ct => ct.language == "en").Name,
                Count = c.Count,
                Price = c.Product.Price

            });
            return new CartSummaryResponse
            {
                Items = item.ToList()
               
            };

        }
        public async Task<BaseResponse> ClearCartAsync(string userId)  
        {

            await _cartRepository.ClearCartAsync(userId);

            return new BaseResponse
            {
                Success = true,
                Massege = "Cart cleared successfully",
                Errors = null,

            };
          
        }
        
    }
}
