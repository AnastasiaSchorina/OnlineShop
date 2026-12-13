namespace OnlineShopWebApplication.Models
{
    public class ProductViewModel {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Cost { get; set; }
        public bool HasDiscount { get; set; }
        public DiscountStatusViewModel? Discount {get; set;} 
        public string? Description { get; set; }
        public List<String>? ImagesUrls { get; set; }
        public String ImagePath => ImagesUrls.Count == 0 ? "/img/EmptyPhoto.jpg" : ImagesUrls[0];
        //public List<String> ImagesPaths => ImagesUrls.Count == 0 ? ["/img/EmptyPhoto.jpg"] : ImagesUrls.ToList();
    }
}
