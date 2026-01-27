using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Models
{
    public enum OrderStatusEnum
    {
       Pending=1,
       Canceled=2,
       Approved=3,
       Shipping=4,
       Delivered=5,

    }
    public enum PaymentMethodEnum
    {
        Cash=1,
        Visa=2,
    }
  
    public class Order
    {
        public int Id { get; set; }
        public OrderStatusEnum OrderStatus { get; set; }=OrderStatusEnum.Pending;
        public DateTime OrderDate { get; set; }= DateTime.UtcNow;
        public PaymentMethodEnum PaymentMethod { get; set; }
        public DateTime? ShippedData { get; set; }

        public string? SessionId { get; set; }
        public string? PaymentId { get; set; }
        public decimal? AmountPaid { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public List<OrderItem> OrderItems { get; set; }
    }
}
