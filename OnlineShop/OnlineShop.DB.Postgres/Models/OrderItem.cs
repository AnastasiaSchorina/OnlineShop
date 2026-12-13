namespace OnlineShop.DB.Postgres.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal CostProduct { get; set; }
        public Order Order { get; set; }
        public int Quantity { get; set; }

    }
}
