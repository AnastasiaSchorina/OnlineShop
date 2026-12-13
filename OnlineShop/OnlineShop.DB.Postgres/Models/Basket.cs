namespace OnlineShop.DB.Postgres.Models
{
    public class Basket
    {       
        public  Guid Id { get; set; }
        public string UserId { get; set; }        
        public DateTime CreationDateTime { get; set; } = DateTime.Now;


        public List<BasketItem> Items { get; set; }
    }
}
