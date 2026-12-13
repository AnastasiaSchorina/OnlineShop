using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Helpers;
using System.Security.Claims;

namespace OnlineShopWebApplication.Controllers
{
    public class CompareController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly ICompareStorage _compareStorage;
        private readonly IUserService _userService;
        public CompareController(IProductsStorage productsStorage, ICompareStorage compareStorage, IUserService userService)
        {
            _productsStorage = productsStorage;
            _compareStorage = compareStorage;
            _userService = userService;
        }
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                userId = _userService.GetUserId();
            }

            var compare = _compareStorage.GetByUserId(userId);
            return View(compare.ToCompareViewModel());
        }

        public IActionResult Add(Guid productId)
        {
            var userId = _userService.GetUserId();
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                _compareStorage.Add(product, userId);           
            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Delete(Guid productId, string userId)
        {
            _compareStorage.Delete(productId, userId);
            return RedirectToAction("Index");
        }

        public IActionResult Clear(string userId)
        {
            _compareStorage.Clear(userId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddAjax(Guid id)
        {
            var userId = GetOrCreateUserId();
            var product = _productsStorage.GetById(id);

            _compareStorage.Add(product, userId);
            var compare = _compareStorage.GetByUserId(userId);

            return Json(new
            {
                success = true,
                count = compare?.Items?.Count ?? 0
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
