using System.ComponentModel.DataAnnotations;
using WebApplication11.Models;

namespace WebApplication11.ViewModels
{
    public class DetailsViewModel
    {
        [Required(ErrorMessage = "Комментарий обязателен")]
        public string? Comment { get; set; }

        public int BookId { get; set; }

        public Book? Book { get; set; }

        public IEnumerable<Comment>? Comments { get; set; }
    }
}
