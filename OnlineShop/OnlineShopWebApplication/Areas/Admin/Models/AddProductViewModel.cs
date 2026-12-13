using OnlineShopWebApplication.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApplication.Areas.Admin.Models
{
    public class AddProductViewModel
    {
        public Guid Id { get; set; }

        [property: Display(Name = "Наименование товара", Prompt = "Наименование товара")]
        [Required(ErrorMessage = "Не указано наименование товара")]
        [DataType(DataType.Text)]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Наименование товара должно быть от {2} до {1} символов")]
        public string Name { get; set; }

        [property: Display(Name = "Цена, руб.", Prompt = "Цена, руб.")]
        [Required(ErrorMessage = "Не указана цена товара")]
        [Range(0, 1000000, ErrorMessage = "Диапазон значений от {1} до {2} руб.")]
        public decimal Cost { get; set; }

        [property: Display(Name = "Cкидка, %", Prompt = "Скидка")]
        public bool HasDiscount { get; set; }

        public DiscountStatusViewModel? Discount { get; set; }

        [property: Display(Name = "Описание товара", Prompt = "Описание товара")]
        [StringLength(4096, ErrorMessage = "Длина строки не должна привышать {1} символов")]

        public string? Description { get; set; }   

        [property: Display(Name = "Выберите фото", Prompt = "Выберите фото")]
        public List<IFormFile>? UploadedImages { get; set; } // Загружаемые файлы
    }
}
