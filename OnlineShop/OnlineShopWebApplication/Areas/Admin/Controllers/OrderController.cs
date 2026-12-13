using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres;
using OnlineShop.DB.Postgres.Interface;
using OnlineShop.DB.Postgres.Models;
using OnlineShopWebApplication.Helpers;
using OnlineShopWebApplication.Models;

namespace OnlineShopWebApplication.Areas.Administrator.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = Constants.AdminRoleName)] // Только администраторы
    public class OrderController : Controller
    {
        private readonly IOrderStorage _orderStorage;       
        public OrderController(IOrderStorage orderStorage) 
        {
            _orderStorage = orderStorage;
        }

        public IActionResult Index()
        {
            var orders = _orderStorage.GetAll();
            return View(orders.ToOrderViewModels());
        }

        public IActionResult Detail(Guid orderId)
        {
            var order = _orderStorage.TryGetById(orderId);
            return View(order.ToOrderViewModel());
        }

        [HttpPost]
        public IActionResult UpdateStatus(Guid id, OrderStatusViewModel status)
        {
            _orderStorage.UpUpdateStatus(id, (OrderStatus)status);
            return RedirectToAction("Index");
        }
    }
}
