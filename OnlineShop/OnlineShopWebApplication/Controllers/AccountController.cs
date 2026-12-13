using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DB.Postgres;
using OnlineShop.DB.Postgres.Interface;
using OnlineShopWebApplication.Models;
using System.Security.Claims;
using User = OnlineShop.DB.Postgres.Models.User;

namespace OnlineShopWebApplication.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IUserService _userService;
        private readonly IBasketStorage _basketStorage;
        private readonly IFavoriteStorage _favoriteStorage;
      

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, 
            IUserService userService, IBasketStorage basketStorage, IFavoriteStorage favoriteStorage)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _userService = userService;
            _basketStorage = basketStorage;
            _favoriteStorage = favoriteStorage;
        }

           public IActionResult Authorization(string returnUrl = "/")
           {
            return View(new Authorization() { ReturnUrl = returnUrl });
           }

           [HttpPost]
          public IActionResult Authorization(Authorization authorization)
          {
            if (!ModelState.IsValid)
            {
                return View(authorization);
            }

            var result = _signInManager.PasswordSignInAsync(authorization.Login, authorization.Password,
                         authorization.IsRememberMe, false).Result;

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Неверный логин или пароль");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // получаем Id текущего пользователя

            if (userId == null)
            {
                return View(authorization);
            }

            var guestId = _userService.GetUserId();

            if (guestId != null && guestId != userId)
            {
                _basketStorage.MergeBaskets(userId, guestId);
                _favoriteStorage.MergeFavorite(userId, guestId);
            }

            _userService.SetUserId(userId);
            return Redirect(authorization.ReturnUrl ?? "/");
        }

       
        public IActionResult Registration(string returnUrl = "/")
        {
            return View(new Registration() { ReturnUrl=returnUrl});
        }

        [HttpPost]
        public IActionResult Registration(Registration registration)
        {
            if (registration.Login == registration.Password)
            {
                ModelState.AddModelError("", "Имя и пароль не должны совпадать");
            }

            if (_userManager.FindByNameAsync(registration.Login).Result != null)
            {
                ModelState.AddModelError("", "Пользователь с таким логином уже зарегистрирован!\r\n" +
                    "Необходимо зарегистрироваться под другим логином!");
            }

            if (_userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == registration.Phone).Result != null)
            {
                ModelState.AddModelError("", "Пользователь с таким номером телефона уже зарегистрирован!\r\n" +
                    "Необходимо зарегистрироваться с другим номером телефона!");
            }


            if (!ModelState.IsValid)
            {
                return View(registration);
            }

            var user = new User()
            {
                Email = registration.Login,
                UserName = registration.Login,
                PhoneNumber = registration.Phone,
                RegistrationDateTime = DateTime.UtcNow,
                FirstName = registration.FirstName,
                LastName = registration.LastName
            };

            var result = _userManager.CreateAsync(user, registration.Password).Result;

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(registration);
            }

            var addRoleResult = _userManager.AddToRoleAsync(user, Constants.UserRoleName).Result;

            if (!addRoleResult.Succeeded)
            {
                return View(registration);
            }

            _signInManager.SignInAsync(user, true).Wait(); //авторизация с сохранением куков        
           return Redirect(registration.ReturnUrl ?? "/");
        }

      
        public IActionResult Success()
        {
            return View();
        }

        public IActionResult Logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _userService.ClearUserId();
            _signInManager.SignOutAsync().Wait();

            return RedirectToAction(nameof(Index), "Home");
        }
    }
}
