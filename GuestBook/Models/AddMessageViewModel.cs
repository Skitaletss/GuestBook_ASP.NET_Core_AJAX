using System.ComponentModel.DataAnnotations;

namespace GuestBook.Models
{
    public class AddMessageViewModel
    {
        [Required(ErrorMessage = "Введите текст сообщения")]
        [Display(Name = "Сообщение")]
        [StringLength(1000, MinimumLength = 1, ErrorMessage = "Сообщение не может быть пустым")]
        public string? MessageText { get; set; }
    }
}
