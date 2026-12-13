using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres;
using OnlineShopWebApplication.Areas.Admin.Models;
using OnlineShopWebApplication.Helpers;
using User = OnlineShop.DB.Postgres.Models.User;

namespace OnlineShopWebApplication.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = Constants.AdminRoleName)] // Только администраторы
    public class UserController : Controller
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserController(SignInManager<User> signInManager, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            _signInManager = signInManager;
            _userManager = userManager; 
            _roleManager = roleManager;
        }

        public IActionResult Index()
        {
            var users = _userManager.Users.ToList();
            return View(users.ToUserViewModels());
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(UserViewModel userViewModel)
        {
            if (_userManager.Users.FirstOrDefault(x=>x.UserName== userViewModel.Login) != null)
            {
                ModelState.AddModelError("",
                    "Такой пользователь уже существует!");
            }

            if (!ModelState.IsValid)
            {
                return View(userViewModel);
            }
            var user = userViewModel.ToUser();
            var result = _userManager.CreateAsync(user).Result;

            if (result.Succeeded)
            {
                _userManager.AddToRoleAsync(user, Constants.UserRoleName).Wait();
            }

            return RedirectToAction("Index");
        }
         
        public async Task<IActionResult> Detail(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            // Получаем роли (дополнительный запрос к БД)
            var userRoles = await _userManager.GetRolesAsync(user);

            var role = _roleManager.FindByNameAsync(userRoles[0]).Result;

            var userViewModel = user.ToUserViewModel();

            if (userRoles != null && userRoles.Count > 0)
            {        
                userViewModel.Role = role.ToRoleViewModel();
            }
            return View(userViewModel);
        }

        public IActionResult Delete(Guid id)
        {
            var user = _userManager.Users.FirstOrDefault(x => x.Id == id.ToString());
            _userManager.DeleteAsync(user).Wait();          
            return RedirectToAction("Index");
        }

        public IActionResult Update(Guid id)
        {
            var user = _userManager.Users.FirstOrDefault(x => x.Id == id.ToString());
            return View(user.ToUserViewModel());         
        }

        [HttpPost]     
        public async Task<IActionResult> Update(UserViewModel userViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(userViewModel);
            }
            var user = _userManager.Users.FirstOrDefault(x => x.UserName == userViewModel.Login);

            user.FirstName = userViewModel.FirstName;
            user.LastName = userViewModel.LastName;
            user.PhoneNumber = userViewModel.Phone;
            user.UserName = userViewModel.Login;

            await _userManager.UpdateAsync(user);

            return RedirectToAction("Detail", new { userViewModel.Id });
        }

        public IActionResult ChangePassword(Guid id)
        {
            var user = _userManager.Users.FirstOrDefault(x => x.Id == id.ToString());
            var changePasswordViewModel = new ChangePasswordViewModel { Login = user.UserName };          
            return View(changePasswordViewModel);
        }

        [HttpPost]      
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel changePasswordViewModel)                  
        {
            if (changePasswordViewModel.Password == changePasswordViewModel.Login)
            {
                ModelState.AddModelError("", "Имя и пароль не должны совпадать");
            }

            if (!ModelState.IsValid)
            {
                return View(changePasswordViewModel);
            }

            var user = _userManager.Users.FirstOrDefault(x => x.UserName == changePasswordViewModel.Login);
            user.PasswordHash = changePasswordViewModel.Password;

            await _userManager.UpdateAsync(user);
          
            return RedirectToAction("Index");
        }

        public IActionResult ChangeRole(Guid id)
        {
            var user = _userManager.Users.FirstOrDefault(x => x.Id == id.ToString());
            var userRoles = _userManager.GetRolesAsync(user).Result;

            var role = _roleManager.FindByNameAsync(userRoles[0]).Result;
            var roles = _roleManager.Roles.ToList();

            var changeRoleViewModel = new ChangeRoleViewModel() { Login = user.UserName, Role = role.Name, Roles = roles.ToRolesViewModel() };
            return View(changeRoleViewModel);
        }

        [HttpPost]
        public IActionResult ChangeRole(ChangeRoleViewModel changeRoleViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(changeRoleViewModel);
            }

            var user = _userManager.Users.FirstOrDefault(x=>x.UserName==changeRoleViewModel.Login);
            var roleDelete = _userManager.GetRolesAsync(user).Result;

            _userManager.AddToRoleAsync(user, changeRoleViewModel.Role).Wait();
            _userManager.RemoveFromRolesAsync(user, roleDelete).Wait();
            _userManager.UpdateAsync(user).Wait();

            return RedirectToAction("Detail", new { user.ToUserViewModel().Id });
        }
    }
}
