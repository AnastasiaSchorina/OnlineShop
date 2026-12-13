namespace OnlineShop.DB.Postgres.Models
{
    public class Product{
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Cost { get; set; }
        public bool HasDiscount { get; set; }
        public DiscountStatus? Discount { get; set; }
        public string? Description { get; set; }
        public List<Image> Images { get; set; }


        public List<Favorite>? Favorites { get; set; }
        public List<Compare>? Compares { get; set; } 
    }
}

