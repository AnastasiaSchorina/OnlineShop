
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApplication.Models
{
    public class OrderViewModel
    {
        public Guid Id { get; set; }

        [ValidateNever]
        public string UserId { get; set; }

        [ValidateNever]
        public List<OrderItemViewModel> Items { get; set; }
   
        [Required]
        public DeliveryUserViewModel DeliveryUser { get; set; }

        [ValidateNever]
        public DateTime CreationDateTime { get; set; } //= DateTime.Now;

        [ValidateNever]
        public OrderStatusViewModel Status { get; set; }

        public decimal? TotalCost => Items?.Sum(Item=>Item.Cost);

        public int? QuantityProduct => Items?.Sum(Item => Item.Quantity);
    }
}
