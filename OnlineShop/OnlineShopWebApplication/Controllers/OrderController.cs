using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres.Interface;
using OnlineShop.DB.Postgres.Models;
using OnlineShopWebApplication.Helpers;
using OnlineShopWebApplication.Models;
using System.Security.Claims;

namespace OnlineShopWebApplication.Controllers
{
   // [Authorize]
    public class OrderController : Controller
    {
        private readonly IBasketStorage _basketStorage;
        private readonly IOrderStorage _orderStorage;
        private readonly IUserService _userService;
        public OrderController(IBasketStorage basketStorage, IOrderStorage orderStorage, IUserService userService)
        {
            _basketStorage = basketStorage;
            _orderStorage = orderStorage;
            _userService = userService;
        }

        public IActionResult Index()
        {
            if (!User.Identity?.IsAuthenticated == true)
            {
                var returnUrl = Url.Action(nameof(Index), "Order");
                return Challenge(new AuthenticationProperties { RedirectUri = returnUrl });
            }

            var userId = _userService.GetUserId();

            var basket = _basketStorage.TryGetByUserId(userId);
            var order = new OrderViewModel()
            {
                Items = basket?.Items.ToBasketItems().ToOrderItemViewModels()              
            };
            return View(order);
        }



        [HttpPost]
        public IActionResult Buy(OrderViewModel order)
        {       
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                var returnUrl = Url.Action(nameof(Index), "Order");
                return Challenge(new AuthenticationProperties { RedirectUri = returnUrl});
            }
            var basket = _basketStorage.TryGetByUserId(userId);       

            if (basket == null)
            {
                return View(nameof(Index), order);
            }

            order.Items = basket.Items.ToBasketItems().ToOrderItemViewModels(); 
      
            order.UserId = userId;

            if (!ModelState.IsValid)
            {
                return View("Index", order);
            }

            var orderDB = new Order()
            {
                UserId = order.UserId,
                DeliveryUser = order.DeliveryUser.ToDeliveryUserDB(),
                Status = (OrderStatus)order.Status,
                Items = basket.Items.ToBasketItems()
            };

            _orderStorage.Add(orderDB);

            _basketStorage.Clear(userId);

            return RedirectToAction(nameof(Successful));
        }
        public IActionResult Successful()
        {
            return View();
        }
    }
}
