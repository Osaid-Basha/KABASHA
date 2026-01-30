using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using KASHOP.DAL.repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.Service
{
    public class CheckoutService : ICheckoutService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IProductRepository _productRepository;

        public CheckoutService(ICartRepository cartRepository,IOrderRepository orderRepository,UserManager<ApplicationUser> userManager, IEmailSender emailSender,IOrderItemRepository orderItemRepository,IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _orderRepository = orderRepository;
            _userManager = userManager;
            _emailSender = emailSender;
            _orderItemRepository = orderItemRepository;
            _productRepository = productRepository;
        }

       

        public async Task<CheckoutResponse> ProcessPaymentAsync(CheckoutRequest request, string userId)
        {
            var cartItems = await _cartRepository.GetCartByUserIdAsync(userId);
            if (!cartItems.Any())
            {
                return new CheckoutResponse
                {
                    Success = false,
                    Massege = "Cart is empty.",
                };
            }
            decimal totalAmount = 0;
           
            foreach (var cart in cartItems)
            {
                if (cart.Product.Quantity < cart.Count)
                {
                    return new CheckoutResponse
                    {
                        Success = false,
                        Massege = $"Product {cart.Product.ProductTrnslations.FirstOrDefault(t=>t.language=="en")} does not have enough stock.",
                    };
                }
                totalAmount+= cart.Product.Price * cart.Count;
            }
            Order order = new Order
            {
                UserId = userId,
                PaymentMethod = request.PaymentMethod,
                AmountPaid = totalAmount,

            };
            if (request.PaymentMethod == PaymentMethodEnum.Cash) 
            {
                return new CheckoutResponse
                {
                    Success = true,
                    Massege = "Order placed successfully. Please pay with cash on delivery.",
                };


            }
            else if (request.PaymentMethod == PaymentMethodEnum.Visa)
            {
                var options = new SessionCreateOptions
                {   
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>(),
                    Mode = "payment",
                    SuccessUrl = $"http://localhost:5000/api/user/Checkout/success?session_id={{CHECKOUT_SESSION_ID}}",
                    CancelUrl = $"http://localhost:5000/api/user/Checkout/cancel",
                    Metadata = new Dictionary<string, string>
                    {
                        { "userId", userId },
             
                    }

                };

                foreach (var cart in cartItems)
                {
                    var translation = cart.Product.ProductTrnslations.FirstOrDefault(t => t.language == "en");
                    options.LineItems.Add(new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = translation.Name,
                            },
                            UnitAmount = (long)(cart.Product.Price * 100),
                        },
                        Quantity = cart.Count,
                    });
                }

                var service = new SessionService();
                var session = service.Create(options);
                order.SessionId = session.Id;
                await _orderRepository.CreateAsync(order);
                return new CheckoutResponse
                {
                    Success = true,
                    Massege = "Redirecting to payment gateway.",
                    Url = session.Url,
                    PaymentId = session.Id,
                };

            }
            else { 
                return new CheckoutResponse
                {
                    Success = false,
                    Massege = "Invalid payment method.",
                };
            }




        }

        public async Task<CheckoutResponse> HandelSuccessAsync(string sessionId)
        {
            var service = new SessionService();
            var session = service.Get(sessionId);
            var userId = session.Metadata["userId"];

            var order = await _orderRepository.GetBySessionIdAsync(sessionId);
            order.PaymentId = session.PaymentIntentId;

            order.OrderStatus = OrderStatusEnum.Approved;
            await _orderRepository.UpdateAsync(order);

            var user =await _userManager.FindByIdAsync(userId);
            var cartItems = await _cartRepository.GetCartByUserIdAsync(userId);
            var orderItems=new List<OrderItem>();
            var productUpdated= new List<(int productId,int quantity)>();
            foreach (var cartItem in cartItems) 
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = cartItem.ProductId,
                    UnitPrice = cartItem.Product.Price,
                    Quantity = cartItem.Count,
                    TotalPrice = cartItem.Product.Price * cartItem.Count, 
                    
                };
                orderItems.Add(orderItem);
                productUpdated.Add((cartItem.ProductId, cartItem.Count));
                
            }
            await _orderItemRepository.CreateAsync(orderItems);
            await _productRepository.DecreaseQuantitesAsync(productUpdated);
            await _cartRepository.ClearCartAsync(userId);
            await _emailSender.SendEmailAsync(user.Email, "Payment Successfully", "<h2>Thank you .... </h2>");
            return new CheckoutResponse
            {
                Success = true,
                Massege = "Payment Completed Succesfully",
            };

        }
    }
}
