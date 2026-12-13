using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Helpers;

namespace OnlineShopWebApplication.Views.Shared.Components.Compare
{
    public class CompareViewComponent : ViewComponent
    {
        private readonly ICompareStorage _compareStorage;
        private readonly IUserService _userService;
        public CompareViewComponent(ICompareStorage compareStorage, IUserService userService)
        {
            _compareStorage = compareStorage;
            _userService = userService;
        }

        public IViewComponentResult Invoke()
        {
            var userId = _userService.GetUserId();  
            
            var compare = _compareStorage.GetByUserId(userId);
            var compareViewModel = Mapping.ToCompareViewModel(compare);
            var productsCount = compareViewModel?.QuantityProduct;       

            return View("Compare", productsCount);
        }
    }
}
