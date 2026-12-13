using OnlineShopWebApplication.Helpers;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApplication.Models
{
    public class DeliveryUserViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Имя покупателя", Prompt = "Ваше имя")]
        [Required(ErrorMessage = "Не указано имя покупателя")]
        [DataType(DataType.Text)]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Длина должна быть от {2} до {1} символов")] 
        public string Name { get; set; }
        
        [Display(Name = "Адрес доставки", Prompt = "Ваш адрес")]
        [Required(ErrorMessage = "Не указан адрес доставки")]
        [DataType(DataType.Text)]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Длина должна быть от {2} до {1} символов")]
        public string Address { get; set; }

        [Display(Name = "Телефон", Prompt = "Ваш телефон")]
        [Required(ErrorMessage = "Не указан телефон покупателя")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"\d{4}-\d{3}-\d{4}")]
        [StringLength(16, MinimumLength = 5, ErrorMessage = "Длина должна быть от {2} до {1} символов")]
        public string Phone { get; set; }

        [Display(Name = "Дата доставки")]
        [Required(ErrorMessage = "Не указана дата доставки")]
        [DataType(DataType.Date)]
        [DateRange]      
        public DateOnly Date { get; set; }

        [Display(Name = "Комментарий", Prompt = "Ваш комментарий")]
        [MaxLength(512, ErrorMessage = "Максимальная длина комментария {1} символов")]
        [DataType(DataType.MultilineText)]
      
        public string ? Comment { get; set; }
    }
}
