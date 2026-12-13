using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Helpers;

namespace OnlineShopWebApplication.Views.Shared.Components.Basket
{
    public class BasketViewComponent : ViewComponent
    {
        private readonly IBasketStorage _basketStorage;
        private readonly IUserService _userService;

        public BasketViewComponent(IBasketStorage basketStorage, IUserService userService)
        {
            _basketStorage = basketStorage;
            _userService = userService;
        }
        public IViewComponentResult Invoke()
        {
            var userId = _userService.GetUserId();

            var basket = _basketStorage.TryGetByUserId(userId); 
            var basketViewModel = Mapping.ToBasketViewModel(basket);

            var productsCount = basket?.ToBasketViewModel().QuantityProduct ?? 0;
            return View("Basket", productsCount);
        }
    }
}
