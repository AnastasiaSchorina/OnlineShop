namespace OnlineShop.DB.Postgres.Models
{
    public class Order
    {
        public Guid Id { get; set; }
   
        public string UserId { get; set; }      
    
        public DeliveryUser DeliveryUser { get; set; }

        public DateTime CreationDateTime { get; set; } = DateTime.UtcNow;
    
        public OrderStatus Status { get; set; }


        public List<OrderItem> Items { get; set; }
    }
}
