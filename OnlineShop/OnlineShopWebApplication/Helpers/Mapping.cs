using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineShop.DB.Postgres.Models;
using OnlineShopWebApplication.Areas.Admin.Models;
using OnlineShopWebApplication.Models;



namespace OnlineShopWebApplication.Helpers
{
    public static class Mapping
    {
        #region Product

        public static List<ProductViewModel> ToProductViewModels(this List<Product> productsDB)
        {
            var productsViewModel = new List<ProductViewModel>();

            foreach (var productDB in productsDB)
            {
                productsViewModel.Add(productDB.ToProductViewModel());
            }

            return productsViewModel;
        }

        public static ProductViewModel ToProductViewModel(this Product productDB)
        {
            return new ProductViewModel()
            {
                Id = productDB.Id,
                Name = productDB.Name,
                Cost = productDB.Cost,
                HasDiscount = productDB.HasDiscount,
                Discount = (DiscountStatusViewModel?)productDB.Discount,
                Description = productDB.Description,
                ImagesUrls = productDB.Images
                .OrderByDescending(x => x.SortOrder)
                .ToList()
                .ToImages()
            };
        }

        public static Product ToProductDb(this ProductViewModel product)
        {
            return new Product()
            {
                Id = product.Id,
                Name = product.Name,
                Cost = product.Cost,
                HasDiscount = product.HasDiscount,
                Discount = (DiscountStatus?)product.Discount,
                Description = product.Description//,
              //  ImageUrl = product.ImageUrl
            };
        }

        #endregion

        #region Basket
        public static List<BasketItemViewModel> ToBasketItemViewModels(this List<BasketItem> basketDBItems)
        {
            var basketItemsViewModel = new List<BasketItemViewModel>();
            foreach (var basketDbItem in basketDBItems)
            {
                basketItemsViewModel.Add(basketDbItem.ToBasketItemViewModel());
            }
            return basketItemsViewModel;
        }
        
        public static BasketItemViewModel ToBasketItemViewModel(this BasketItem basketDBItem)
        {
            return new BasketItemViewModel()
            {
                Id = basketDBItem.Id,
                Product = basketDBItem.Product.ToProductViewModel(),
                Quantity = basketDBItem.Quantity,
            };
        }

        //----------для Order----------------------
        public static BasketItem ToBasketItemDB(this BasketItemViewModel basketItem)
        {
            return new BasketItem()
            {
                Id = basketItem.Id,
                Product = basketItem.Product.ToProductDb(),
                Quantity = basketItem.Quantity,
            };
        }

        public static BasketViewModel? ToBasketViewModel(this Basket? basketBD)
        {
            if (basketBD == null)
            {
                return null;
            }

            return new BasketViewModel()
            {
                Id = basketBD.Id,
                UserId = basketBD.UserId,
                Items = basketBD.Items.ToBasketItemViewModels(),
            };
        }

        public static List<OrderItem> ToBasketItems(this List<BasketItem> basketDBItems)
        {
            var orderItems = new List<OrderItem>();
            foreach (var basketDBItem in basketDBItems)
            {
                orderItems.Add(basketDBItem.ToOrderItem());
            }
            return orderItems;
        }
        #endregion

        #region Compare

        public static CompareViewModel? ToCompareViewModel(this Compare? compareDb)
        {
            if (compareDb == null)
            {
                return null;
            }

            return new CompareViewModel()
            {
                Id = compareDb.Id,
                UserId = compareDb.UserId,
                Products = compareDb.Items.ToCompareProductViewModels(),
            };
        }

        public static List<ProductViewModel> ToCompareProductViewModels(this List<Product> compareDbItems)
        {
            var compareViewModel = new List<ProductViewModel>();
            foreach (var compareDbItem in compareDbItems)
            {
                compareViewModel.Add(compareDbItem.ToProductViewModel());
            }
            return compareViewModel;
        }

        #endregion

        #region Favorite

        public static FavoriteViewModel? ToFavoriteViewModel(this Favorite? favoriteDb)
        {
            if (favoriteDb == null)
            {
                return null;
            }

            return new FavoriteViewModel()
            {
                Id = favoriteDb.Id,
                UserId = favoriteDb.UserId,
                Products = favoriteDb.Items.ToFavoriteProductViewModels(),
            };
        }

        public static List<ProductViewModel> ToFavoriteProductViewModels(this List<Product> favoriteDbItems)
        {
            var favoriteViewModel = new List<ProductViewModel>();
            foreach (var favoriteDbItem in favoriteDbItems)
            {
                favoriteViewModel.Add(favoriteDbItem.ToProductViewModel());
            }
            return favoriteViewModel;
        }

        #endregion

        #region DeliveryUser

        public static DeliveryUserViewModel ToDeliveryUserViewModel(this DeliveryUser deliveryUserDB)
        {
            return new DeliveryUserViewModel()
            {
                Id = deliveryUserDB.Id,
                Name = deliveryUserDB.Name,
                Address = deliveryUserDB.Address,
                Phone = deliveryUserDB.Phone,
                Date = deliveryUserDB.Date,
                Comment = deliveryUserDB.Comment                
            };
        }

        public static DeliveryUser ToDeliveryUserDB(this DeliveryUserViewModel deliveryUser)
        {
            return new DeliveryUser()
            {            
                Name = deliveryUser.Name,
                Address = deliveryUser.Address,
                Phone = deliveryUser.Phone,
                Date = deliveryUser.Date,
                Comment = deliveryUser.Comment
            };
        }

        #endregion

        #region Order       

        public static OrderViewModel? ToOrderViewModel(this Order? orderDB)
        {
            if (orderDB == null)
            {
                return null;
            }

            return new OrderViewModel()
            {
                Id = orderDB.Id,
                UserId = orderDB.UserId,
                Status = (OrderStatusViewModel)orderDB.Status,
                CreationDateTime = orderDB.CreationDateTime,
                DeliveryUser = orderDB.DeliveryUser.ToDeliveryUserViewModel(),
                Items = orderDB.Items.ToOrderItemViewModels()
            };
        }

        public static List<OrderItemViewModel> ToOrderItemViewModels(this List<OrderItem> orderDBItems)
        {
            var orderItemsViewModel = new List<OrderItemViewModel>();
            foreach (var orderDBItem in orderDBItems)
            {
                orderItemsViewModel.Add(orderDBItem.ToOrderItemViewModel());
            }
            return orderItemsViewModel;
        }

        public static OrderItemViewModel ToOrderItemViewModel(this OrderItem orderDBItem)
        {
            return new OrderItemViewModel()
            {
                Id = orderDBItem.Id,
                Name = orderDBItem.Name,
                CostProduct = orderDBItem.CostProduct,            
                Quantity = orderDBItem.Quantity,
            };
        }


        public static OrderItem ToOrderItem(this BasketItem basketDBItem)
        {
            return new OrderItem()
            { 
                Name = basketDBItem.Product.Name,
                CostProduct = basketDBItem.Product.Cost,            
                Quantity = basketDBItem.Quantity,                
            };
        }

        public static List<OrderViewModel> ToOrderViewModels(this List<Order> orders)
        {
            var orderViewModels = new List<OrderViewModel>();
            foreach (var order in orders) 
            {
                orderViewModels.Add(order.ToOrderViewModel());
            }
            return orderViewModels;
        }
        #endregion

        #region User 

        public static List<UserViewModel> ToUserViewModels(this List<User> users)
        {
            var userViewModels = new List<UserViewModel>();
            foreach (var user in users)
            {
                userViewModels.Add(user.ToUserViewModel());
            }
            return userViewModels;
        }

        public static UserViewModel ToUserViewModel(this User user)
        {          
            return new UserViewModel()
            {
                Id = Guid.Parse(user.Id),
                Login = user.UserName,
                Phone = user.PhoneNumber,
                FirstName = user.FirstName,
                LastName = user.LastName,
                CreationDateTime = user.RegistrationDateTime,
                Password = user.PasswordHash
            };            
        }

        public static User ToUser(this UserViewModel userViewModel)
        {
            return new User()
            {             
                UserName = userViewModel.Login,
                Email = userViewModel.Login,
                PhoneNumber = userViewModel.Phone,
                FirstName = userViewModel.FirstName,
                LastName = userViewModel.LastName,
                RegistrationDateTime = DateTime.UtcNow,
                PasswordHash = userViewModel.Password          
            };
        }

        #endregion

        #region Role

        public static RoleViewModel ToRoleViewModel(this IdentityRole role)
        {
            return new RoleViewModel()
            {
               Id = Guid.Parse(role.Id),
               Name = role.Name            
            };
        }

        public static List<SelectListItem> ToRolesViewModel(this List<IdentityRole> roles)
        {
            var rolesViewModels = new List<SelectListItem>();

            foreach (var role in roles)
            {
                rolesViewModels.Add(new SelectListItem() { Value = role.Name.ToString(), Text = role.Name});
            }
            return rolesViewModels;
        }

        public static List<RoleViewModel> ToRolesViewModeList(this List<IdentityRole> roles)
        {
            var roleViewModels = new List<RoleViewModel>();

            foreach (var role in roles)
                roleViewModels.Add(role.ToRoleViewModel());

            return roleViewModels;
        }

        public static IdentityRole ToRole(this RoleViewModel roleViewModel)
        {
            return new IdentityRole() { Name = roleViewModel.Name};
        }
        #endregion


        #region Image

        public static Image ToImage(this string image, int number)
        {  
            if (number == 0)
            {
                return new Image()
                {
                    Url = image,
                    SortOrder = 1
                };
            }
            return new Image()
            {
                Url = image
            };
        }

        public static List<string> ToImages(this List<Image> images)
        {
            var imagesViewModels = new List<string>();
            foreach(var image in images)
                imagesViewModels.Add(image.Url.ToString());
            return imagesViewModels;
        }

        public static List<Image> ToImages(this List<String> images)
        {
            var imagesDB = new List<Image>();

            for (var i = 0; i < images.Count; i++)
            {
                imagesDB.Add(images[i].ToImage(i));
            }          
            return imagesDB;
        }
        #endregion

        #region CreateNewProduct

        public static Product ToProductDb(this AddProductViewModel сreateNewProductViewModel, List<string> imagesPaths)
        {
            return new Product()
            {
                Id = сreateNewProductViewModel.Id,
                Name = сreateNewProductViewModel.Name,
                Cost = сreateNewProductViewModel.Cost,
                HasDiscount = сreateNewProductViewModel.HasDiscount,
                Discount = (DiscountStatus?)сreateNewProductViewModel.Discount,
                Description = сreateNewProductViewModel.Description,
                Images = ToImages(imagesPaths)                    
            };
        }

        #endregion


        #region ChangeProductViewModel

        public static ChangeProductViewModel ToChangeProductViewModel(this Product productDB)
        {
            return new ChangeProductViewModel()
            {
                Id = productDB.Id,
                Name = productDB.Name,
                Cost = productDB.Cost,
                HasDiscount = productDB.HasDiscount,
                Discount = (DiscountStatusViewModel?)productDB.Discount,
                Description = productDB.Description,
                ImagesUrls = productDB.Images
                .OrderByDescending(x => x.SortOrder)
                .ToList()
                .ToImages()
            };
        }

        public static Product ToProductDb(this ChangeProductViewModel changeProductViewModel)
        {
            return new Product()
            {
                Id = changeProductViewModel.Id,
                Name = changeProductViewModel.Name,
                Cost = changeProductViewModel.Cost,
                HasDiscount = changeProductViewModel.HasDiscount,
                Discount = (DiscountStatus?)changeProductViewModel.Discount,
                Description = changeProductViewModel.Description,
                Images = changeProductViewModel.ImagesUrls.ToImages()
            };
        }

        #endregion
    }
}

