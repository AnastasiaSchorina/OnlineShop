namespace OnlineShopWebApplication.Models
{
    public class OrderItemViewModel
    {
        public Guid Id { get; set; }
        //public ProductViewModel Product { get; set; }
        public string Name { get; set; }
        public decimal CostProduct {  get; set; }
        public OrderViewModel Order { get; set; }
        public int Quantity { get; set; }

        public decimal Cost
        {
            get
            {
                return CostProduct * Quantity;
            }
        }
    }
}
