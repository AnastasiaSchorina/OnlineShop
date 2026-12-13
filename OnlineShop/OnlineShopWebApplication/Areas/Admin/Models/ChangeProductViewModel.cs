using OnlineShopWebApplication.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApplication.Areas.Admin.Models
{
    public class ChangeProductViewModel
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
        public List<String>? ImagesUrls { get; set; }

        public String ImagePath => ImagesUrls.Count == 0 ? "/img/EmptyPhoto.jpg" : ImagesUrls[0];       

        [property: Display(Name = "Добавить фото", Prompt = "Добавить фото")]
        public IFormFile? UploadedImage { get; set; } // Загружаемый файл

        [property: Display(Name = "Удалить фото", Prompt = "Удалить фото")]
        public IFormFile? DeleteImage { get; set; } // Удаляемый файл
    }
}
