using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApplication.Models
{
    public class Registration
    {
        [Display(Name = "Логин", Prompt = "alex@email.ru")]
        [Required(ErrorMessage = "Не указан логин") ]
        [EmailAddress(ErrorMessage = "Введите валидный email")]
        [StringLength(30, MinimumLength =5, ErrorMessage = "Длина должна быть от {2} до {1} символов")]
        [DataType(DataType.EmailAddress)]
        public string Login { get; set; }

        [Display(Name = "Пароль", Prompt = "Ваш пароль")]
        [Required(ErrorMessage = "Не указан пароль")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Длина пароля должна быть от {2} до {1} символов")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Подтвердите пароль", Prompt = "Повторите пароль")]
        [Required(ErrorMessage = "Не указан повторный пароль")]
        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        [Display(Name = "Телефон", Prompt = "8999-999-9999")]
        [Required(ErrorMessage = "Не указан телефон")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"\d{4}-\d{3}-\d{4}", ErrorMessage = "Не верно указан номер телефона. Шаблон для примера 8999-999-9999")]     
        public string Phone { get; set; }   


        [Display(Name = "Имя", Prompt = "Ваше имя")]
        [Required(ErrorMessage = "Не указано имя")]
        [DataType(DataType.Text)]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Имя должно быть от {2} до {1} символов")]
        public string FirstName { get; set; }   


        [Display(Name = "Фамилия", Prompt = "Ваша фамилия")]
        [Required(ErrorMessage = "Не указана фамилия")]
        [DataType(DataType.Text)]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Фамилия должна быть от {2} до {1} символов")]
        public string LastName { get; set; }

        public string? ReturnUrl { get; set; }


        public static bool operator ==(Registration registration, Registration other)
        {
            return registration.Login == other.Login && registration.Password == other.Password;
        }

        public static bool operator !=(Registration registration, Registration other)
        {
            return !(registration == other);
        }
    }
}
