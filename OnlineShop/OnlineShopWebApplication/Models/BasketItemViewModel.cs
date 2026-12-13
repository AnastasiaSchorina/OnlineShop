namespace OnlineShopWebApplication.Models
{
    public class BasketItemViewModel
    {
        public Guid Id { get; set; }
        public ProductViewModel Product { get; set; }
        public BasketViewModel Basket { get; set; }
        public OrderViewModel Order { get; set; }
        public int Quantity { get; set; }

        public decimal Cost
        {
            get
            {
                return Product.Cost * Quantity;
            }
        }
    }
}

