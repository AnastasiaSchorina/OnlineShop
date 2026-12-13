using Microsoft.AspNetCore.Mvc;

namespace OnlineShopWebApplication.Controllers
{
    public class StartController : Controller
    {
        public IActionResult Hello()
        {
            int hour = DateTime.Now.Hour; 

            if (hour < 6)
                return Content("Доброе утро");

            if (hour < 12)
                return Content("Добрый день");

            if (hour < 18)
                return Content("Добрый вечер");

            return Content("Доброй ночи");
        }
    }
}
