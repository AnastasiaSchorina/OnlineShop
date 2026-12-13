using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApplication.Models
{
    public class Authorization
    {
        [Display(Name="Логин", Prompt= "alex@email.ru")]
        [Required(ErrorMessage = "Не указан логин")]
        [EmailAddress(ErrorMessage = "Введите валидный email")]
        [StringLength(30, MinimumLength =5, ErrorMessage = "Длина должна быть от {2} до {1} символов")]
        [DataType(DataType.EmailAddress)]
        public string Login { get; set; }

        [Display(Name = "Пароль", Prompt = "Ваш пароль")]
        [Required(ErrorMessage ="Не указан пароль")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Длина должна быть от {2} до {1} символов")]
        [DataType(DataType.Password)]
        public string Password { get; set; }       

        [Display(Name = "Запомнить меня")]      
        public bool IsRememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
