namespace OnlineShopWebApplication.Models
{
    public class CompareViewModel
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public List<ProductViewModel> Products { get; set; }


        public int QuantityProduct
        {
            get
            {
                return Products.Count;
            }                
        }
    }
}
