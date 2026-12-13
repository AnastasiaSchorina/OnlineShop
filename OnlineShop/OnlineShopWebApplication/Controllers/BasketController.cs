using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Helpers;
using System.Security.Claims;

namespace OnlineShopWebApplication.Controllers
{
   
    public class BasketController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly IBasketStorage _basketStorage;
        private readonly IUserService _userService;
        public BasketController(IProductsStorage productsStorage, IBasketStorage basketStorage, IUserService userService)
        {
            _productsStorage = productsStorage;
            _basketStorage = basketStorage;
            _userService = userService;
        }

       // [Authorize]
        public IActionResult Index()
        {
            var userId = _userService.GetUserId();
            var basket = _basketStorage.TryGetByUserId(userId);       
            return View(basket.ToBasketViewModel());
        }

        public IActionResult Add(Guid id)
        {
            var userId = _userService.GetUserId();
            var product = _productsStorage.GetById(id);
            var basket = _basketStorage.Add(product, userId);        
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Subtract(Guid id)
        {
            var userId = _userService.GetUserId();
            var product = _productsStorage.GetById(id);
            var basket = _basketStorage.Add(product, userId);     
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Clear()
        {
            var userId = _userService.GetUserId();
            _basketStorage.Clear(userId);         
            return RedirectToAction(nameof(Index));
        }


        public IActionResult Delete(Guid Id)
        {
            var userId = _userService.GetUserId();
            _basketStorage.Delete(Id, userId);      
            return RedirectToAction("Index");
        }

        public IActionResult DeleteOffCanvas(Guid Id)
        {
            var userId = _userService.GetUserId();
            _basketStorage.Delete(Id, userId);       
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(Guid productId, int quantity)
        {
            var userId = _userService.GetUserId();

            if (quantity <= 0)
            {
                quantity = 1;
            }

            _basketStorage.UpdateQuantity(productId, userId, quantity);         

            var basket = _basketStorage.TryGetByUserId(userId);       

            // Вычисляем цену за единицу товара, чтобы вернуть корректную lineTotal
            var item = basket?.Items.FirstOrDefault(x => x.Product.Id == productId);
            var unitPrice = item?.Product.Cost ?? 0;

            return Json(new
            {
                success = true,
                totalCost = basket?.Items.Sum(x => x.Product.Cost * x.Quantity),
                productId,
                totalNumber = basket?.Items.Sum(x => x.Quantity),
                lineTotal = unitPrice * quantity
            });
        }

        [HttpPost]
        public IActionResult DeleteAjax(Guid id)
        {
            var userId = _userService.GetUserId();
            _basketStorage.Delete(id, userId);        
            var basket = _basketStorage.TryGetByUserId(userId);
            var basketViewModel = basket?.ToBasketViewModel();

            return Json(new
            {
                success = true,
                totalCost = basket?.Items.Sum(x => x.Product.Cost * x.Quantity) ?? 0,
                totalNumber = basket?.Items.Sum(x => x.Quantity) ?? 0,
                isEmpty = basketViewModel == null || basketViewModel.Items.Count == 0
            });
        }

        [HttpPost]
        public IActionResult AddAjax(Guid id)
        {
            var product = _productsStorage.GetById(id);

            var userId = GetOrCreateUserId();         
            var basket = _basketStorage.Add(product, userId);        
            var basketViewModel = basket?.ToBasketViewModel();
            return Json(new
            {
                success = true,
                basketOffCanvas = basketViewModel
            });
        }

        public string GetOrCreateUserId()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return User.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            var userId = _userService.GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                userId = Guid.NewGuid().ToString();
                _userService.SetUserId(userId);
            }
            return userId;
        }
    }
}
