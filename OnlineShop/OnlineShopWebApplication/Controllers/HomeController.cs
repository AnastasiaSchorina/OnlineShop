using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Helpers;

namespace OnlineShopWebApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        public HomeController(IProductsStorage productsStorage)
        {
            _productsStorage = productsStorage;
        }

        public IActionResult Index()
        {
            var productsDb = _productsStorage.GetAll();
            return View(Mapping.ToProductViewModels(productsDb));
        }

        [HttpPost]
        public IActionResult Search(string query)
        {
            var products = _productsStorage.Search(query);
            return View(Mapping.ToProductViewModels(products));
        }
    }
}
