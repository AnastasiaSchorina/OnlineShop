using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApplication.Areas.Admin.Models
{
    public class RoleViewModel
    {
        [Display(Name = "Наименование роли", Prompt = "Наименование роли")]
        [Required(ErrorMessage = "Не указано наименование роли")]
        [StringLength(50, MinimumLength =2, ErrorMessage = "Наименование роли должно быть от {2} до {1} символов")]
        [DataType(DataType.Text)]
        public string Name { get; set; }
      
        public Guid Id { get; set; }      
    }
}
