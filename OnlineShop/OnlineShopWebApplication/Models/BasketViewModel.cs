namespace OnlineShopWebApplication.Models
{
    public class BasketViewModel
    {       
        public  Guid Id { get; set; }
        public string UserId { get; set; }
        public List<BasketItemViewModel> Items { get; set;} 

        public  int QuantityProduct 
        {
            get
            {
                int quantityProduct = 0;
                foreach (var item in Items)
                {
                    quantityProduct += item.Quantity;
                }              
                return quantityProduct;
            }           
        }

        public  decimal TotalCost
        {
            get
            {
                decimal totalCost = 0.0M;
                foreach (var item in Items)
                {
                    totalCost += item.Cost;
                }
                return totalCost;
            }          
        }
    }
}
