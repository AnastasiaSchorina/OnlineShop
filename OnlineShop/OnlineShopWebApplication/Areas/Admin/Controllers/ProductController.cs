using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Areas.Admin.Models;
using OnlineShopWebApplication.Helpers;

namespace OnlineShopWebApplication.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = Constants.AdminRoleName)] // Только администраторы
    public class ProductController : Controller
    {
        private readonly IProductsStorage _productsStorage;  
        private readonly ImagesProvider _imagesProvider;      
     
        public ProductController(IProductsStorage productsStorage, ImagesProvider imagesProvider)
        {
            _productsStorage = productsStorage;
            _imagesProvider = imagesProvider;
        }
        public IActionResult Index()
        {
            var productsDb = _productsStorage.GetAll();
            return View(Mapping.ToProductViewModels(productsDb));
        }

        public IActionResult Delete(Guid id)
        {
            _productsStorage.Delete(id);
            return RedirectToAction("Index");
        }

        public IActionResult Add()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Add(AddProductViewModel createNewProductViewModel)
        {
            var imagesUrls = new List<string>();
            if (!ModelState.IsValid)
            {
                return View(createNewProductViewModel);
            }
            var addImagesFiles = createNewProductViewModel.UploadedImages;

            if (addImagesFiles != null)
            {             
                imagesUrls = _imagesProvider.SaveFiles(addImagesFiles, ImagesFolder.Products);
            }
            var productDb = createNewProductViewModel.ToProductDb(imagesUrls);                       
             _productsStorage.Add(productDb);
            
            return RedirectToAction("Index");
        }


        public IActionResult Update(Guid id)
        {
            var productDb = _productsStorage.GetById(id);  
            return View(productDb.ToChangeProductViewModel());  
        }

        [HttpPost]
        public IActionResult Update(ChangeProductViewModel changeProductViewModel)
        {            
            if (!ModelState.IsValid)
            {
                return View(changeProductViewModel);
            }          
            var addImageFile = changeProductViewModel.UploadedImage;

            if (addImageFile != null)
            {
                var imageUrl = _imagesProvider.SaveFile(addImageFile, ImagesFolder.Products);
                changeProductViewModel.ImagesUrls.Add(imageUrl);
            }

            var deleteImageFile = changeProductViewModel.DeleteImage;
            if (deleteImageFile != null)
            {
                var deleteImageUrl = "/img/Products/"+deleteImageFile.FileName;
                changeProductViewModel.ImagesUrls.Remove(deleteImageUrl);
            }

            var productDb = changeProductViewModel.ToProductDb();
            _productsStorage.Update(productDb);

            return RedirectToAction("Index");
        }
    }
}
