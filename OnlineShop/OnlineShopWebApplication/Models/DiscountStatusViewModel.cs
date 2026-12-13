using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApplication.Models
{
    public enum DiscountStatusViewModel
    {
        [Display(Name = "5")] Five = 5,
        [Display(Name = "10")] Ten = 10,
        [Display(Name = "15")] Fifteen = 15,
        [Display(Name = "20")] Twenty = 20,
        [Display(Name = "30")] Thirty = 30,
        [Display(Name = "50")] Fifty = 50
    }
}
