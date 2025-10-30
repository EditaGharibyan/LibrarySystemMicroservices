using System.ComponentModel.DataAnnotations;

namespace LibraryService.DTOs
{
    public class CreateBookDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Author { get; set; } = string.Empty;
        public string? ISBN { get; set; }
    }
}