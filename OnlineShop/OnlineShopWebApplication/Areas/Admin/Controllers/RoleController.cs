using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.DB.Postgres;
using OnlineShopWebApplication.Areas.Admin.Models;
using OnlineShopWebApplication.Helpers;

namespace OnlineShopWebApplication.Areas.Administrator.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = Constants.AdminRoleName)] // Только администраторы
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager; 
        public RoleController(RoleManager<IdentityRole> roleManager) 
        {
            _roleManager = roleManager;
        }    

        public IActionResult Index()
        {
            var roles = _roleManager.Roles.ToList();
            return View(roles.ToRolesViewModeList());         
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(RoleViewModel roleViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(roleViewModel);
            }

            _roleManager.CreateAsync(roleViewModel.ToRole()).Wait();     
            return RedirectToAction("Index");
        }

        public IActionResult Delete(Guid roleId)
        {
            var role = _roleManager.Roles.FirstOrDefault(x=>x.Id==roleId.ToString());         
            _roleManager.DeleteAsync(role).Wait();      
            return RedirectToAction("Index");
        }
    }
}
