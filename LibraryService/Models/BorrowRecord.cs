using System.ComponentModel.DataAnnotations;

namespace LibraryService.Models
{
    public class BorrowRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BookId { get; set; }
        public Book Book { get; set; } = null!;
        [Required]
        public Guid UserId { get; set; }
        public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReturnedAt { get; set; }
    }
}