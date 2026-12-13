using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Helpers;

namespace OnlineShopWebApplication.Views.Shared.Components.Favorites
{
    public class FavoriteViewComponent : ViewComponent
    {
        private readonly IFavoriteStorage _favoriteStorage;
        private readonly IUserService _userService;
        public FavoriteViewComponent(IFavoriteStorage favoritesStorage, IUserService userService)
        {
            _favoriteStorage = favoritesStorage;
            _userService = userService;
        }

        public IViewComponentResult Invoke()
        {
            var userId = _userService.GetUserId();

            var favorite = _favoriteStorage.GetByUserId(userId);     
            var favoriteViewModel = Mapping.ToFavoriteViewModel(favorite);
            var productsCount = favoriteViewModel?.QuantityProduct;

            return View("Favorite", productsCount);
        }
    }
}

