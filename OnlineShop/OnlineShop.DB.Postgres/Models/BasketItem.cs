namespace OnlineShop.DB.Postgres.Models
{
    public class BasketItem
    {
        public Guid Id { get; set; }
        public Product Product { get; set; }
        public Basket? Basket { get; set; }   
        public int Quantity { get; set; }
    }
}
