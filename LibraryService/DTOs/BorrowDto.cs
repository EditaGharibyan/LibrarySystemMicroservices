using System.ComponentModel.DataAnnotations;

namespace LibraryService.DTOs
{
    public class BorrowDto
    {
        [Required]
        public Guid BookId { get; set; }
    }
}