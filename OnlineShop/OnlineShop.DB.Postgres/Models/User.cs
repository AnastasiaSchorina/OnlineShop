
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.DB.Postgres.Models
{
    public class User: IdentityUser
    {
        public DateTime RegistrationDateTime { get; set; }  // Дополнительное поле
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

    }
}
