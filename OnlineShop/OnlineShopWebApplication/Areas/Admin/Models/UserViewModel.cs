using System.ComponentModel.DataAnnotations;


namespace OnlineShopWebApplication.Areas.Admin.Models
{
    public class UserViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Логин", Prompt = "Логин")]
        [Required(ErrorMessage = "Не указан логин пользователя")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Введите валидный email")]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Логин должен быть от {2} до {1} символов")]
        public string Login { get; set; }
      
        [Display(Name = "Пароль", Prompt = "Ваш пароль")]
        [Required(ErrorMessage = "Не указан пароль")]
        [StringLength(200, MinimumLength = 6, ErrorMessage = "Длина пароля должна быть от {2} до {1} символов")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Имя покупателя", Prompt = "Ваше имя")]
        [Required(ErrorMessage = "Не указано имя пользователя")]
        [DataType(DataType.Text)]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Длина должна быть от {2} до {1} символов")]
        public string FirstName { get; set; }

        [Display(Name = "Фамилия покупателя", Prompt = "Ваша фамилия")]
        [Required(ErrorMessage = "Не указана фамилия пользователя")]
        [DataType(DataType.Text)]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Длина должна быть от {2} до {1} символов")]
        public string LastName { get; set; }

        [Display(Name = "Телефон", Prompt = "8999-999-9999")]
        [Required(ErrorMessage = "Не указан телефон пользователя")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"\d{4}-\d{3}-\d{4}", ErrorMessage = "Не верно указан номер телефона. Шаблон для примера 8999-999-9999")]
        public string Phone { get; set; }

        public RoleViewModel? Role { get; set; }
    
        public DateTime CreationDateTime { get; set; }       
    }
}
