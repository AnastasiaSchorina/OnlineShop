using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Helpers;

namespace OnlineShopWebApplication.Views.Shared.Components.OffCanvasBasket
{
    public class OffCanvasBasketViewComponent : ViewComponent
    {
        private readonly IBasketStorage _basketStorage;
        private readonly IUserService _userService;
        public OffCanvasBasketViewComponent(IBasketStorage basketStorage, IUserService userService)
        {
            _basketStorage = basketStorage;
            _userService = userService;
        }

        public IViewComponentResult Invoke()
        {
            var userId = _userService.GetUserId();

            var basket = _basketStorage.TryGetByUserId(userId);        
            var basketViewModel = basket?.ToBasketViewModel();
            return View("OffCanvasBasket", basketViewModel);
        }
    }
}
