using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryService.Data;
using LibraryService.DTOs;
using LibraryService.Models;
using LibraryService.Services;

namespace LibraryService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "User")] 
    public class BorrowController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        private readonly IUserServiceClient _userClient;

        public BorrowController(LibraryDbContext context, IUserServiceClient userClient)
        {
            _context = context;
            _userClient = userClient;
        }

        [HttpPost("borrow")]
        public async Task<IActionResult> BorrowBookAsync([FromBody] BorrowDto dto)
        {
            var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? Guid.Empty.ToString());
            var role = await _userClient.GetUserRoleAsync(userId); 
            if (role != "User") return Forbid(); 

            var book = await _context.Books.FindAsync(dto.BookId);
            if (book == null || !book.IsAvailable) return BadRequest("Book not available.");

            var borrow = new BorrowRecord
            {
                BookId = dto.BookId,
                UserId = userId,
                BorrowedAt = DateTime.UtcNow
            };

            book.IsAvailable = false;
            _context.BorrowRecords.Add(borrow);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Book borrowed successfully." });
        }

        [HttpPost("return/{bookId}")]
        public async Task<IActionResult> ReturnBookAsync(Guid bookId)
        {
            var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? Guid.Empty.ToString());
            var role = await _userClient.GetUserRoleAsync(userId);
            if (role != "User") return Forbid();

            var borrow = await _context.BorrowRecords
                .FirstOrDefaultAsync(b => b.BookId == bookId && b.UserId == userId && b.ReturnedAt == null);

            if (borrow == null) return NotFound("No active borrow found.");

            borrow.ReturnedAt = DateTime.UtcNow;
            var book = await _context.Books.FindAsync(bookId);
            book.IsAvailable = true;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Book returned successfully." });
        }
    }
}