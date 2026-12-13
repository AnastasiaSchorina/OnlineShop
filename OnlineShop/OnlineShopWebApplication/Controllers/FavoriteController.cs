using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Helpers;
using System.Security.Claims;

namespace OnlineShopWebApplication.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly IFavoriteStorage _favoriteStorage;
        private readonly IProductsStorage _productsStorage;
        private readonly IUserService _userService;
        public FavoriteController(IFavoriteStorage favoriteStorage, IProductsStorage productsStorage, IUserService userService)
        {
            _favoriteStorage = favoriteStorage;
            _productsStorage = productsStorage;
            _userService = userService;
        }
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                userId = _userService.GetUserId();
            }
           
            var favorite = _favoriteStorage.GetByUserId(userId);        
            return View(favorite.ToFavoriteViewModel());
        }

        public IActionResult Add(Guid productId)
        {
            var userId = _userService.GetUserId();
            var product = _productsStorage.GetById(productId);
            _favoriteStorage.Add(product, userId);
          
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Delete(Guid productId, string userId)
        {
            _favoriteStorage.Remove(productId, userId);      
            return RedirectToAction("Index");
        }

        public IActionResult Clear(string userId)
        {
            _favoriteStorage.Clear(userId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddAjax(Guid id)
        {
            var userId = GetOrCreateUserId();
            var product = _productsStorage.GetById(id);

            _favoriteStorage.Add(product, userId);
            var favorite = _favoriteStorage.GetByUserId(userId);

            return Json(new
            {
                success = true,
                count = favorite?.Items?.Count ?? null
            });
        }

        public string GetOrCreateUserId()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return User.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            var userId = _userService.GetUserId();

            if (userId == null)
            {
                userId = Guid.NewGuid().ToString();
                _userService.SetUserId(userId);
            }
            return userId;
        }
    }
}
