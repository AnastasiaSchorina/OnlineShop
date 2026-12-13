using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Helpers;

namespace OnlineShopWebApplication.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductsStorage _clothesStorage;
        public ProductController(IProductsStorage clothesStorage)
        {
            _clothesStorage = clothesStorage;
        }

        public IActionResult Index(Guid id)
        {
            var productDb = _clothesStorage.GetById(id);
            var productViewModel = Mapping.ToProductViewModel(productDb);
            return View(productViewModel);          
        }
    }
}
