
using Microsoft.AspNetCore.Http;
using OnlineShop.DB.Postgres.Interface;

namespace OnlineShop.DB.Postgres.Storages
{
    public class UserService : IUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetUserId()=>       
            _httpContextAccessor.HttpContext.Request.Cookies["UserId"];
       

        public void ClearUserId()=>       
            _httpContextAccessor.HttpContext.Response.Cookies.Delete("UserId");


        public void SetUserId(string userId) =>
            _httpContextAccessor.HttpContext.Response.Cookies.Append("UserId", userId, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });
       
    }

}
