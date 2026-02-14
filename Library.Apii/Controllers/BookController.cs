using Library.Application.Interfaces;
using Library.Application.DTOs;
using Library.Infrastructure.Data;
using Library.Infrastructure.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Library.Domain.Entities;

namespace Library.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookRepository _bookRepo;
        private readonly LibraryDbContext _dbContext;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IBorrowRequestRepository _borrowRequestRepository;
        public BookController(LibraryDbContext dbContext, IHubContext<NotificationHub> hubContext, IBookRepository bookRepo)
        {
            _dbContext = dbContext;
            _hubContext = hubContext;
            _bookRepo = bookRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _bookRepo.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpGet("GetBookByID/ {id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _bookRepo.GetByIdAsync(id);
            return book == null ? NotFound() : Ok(book);
        }

        [HttpGet("GetCategory/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var books = await _bookRepo.GetBooksByCategoryAsync(categoryId);
            return Ok(books);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("ADD Book")]
        public async Task<IActionResult> Create([FromBody] BookDto dto)
        {
            await _bookRepo.AddBookAsync(dto);
            await _dbContext.SaveChangesAsync();

            return Ok("Book added successfully");
           
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete Book{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _bookRepo.DeleteBookAsync(id);
            return Ok("Book deleted successfully");
        }

        [Authorize]
        [HttpPost("borrow/{bookId}")]
        public async Task<IActionResult> BorrowBook(int bookId)
        {
            var username = User.Identity?.Name;

            var borrowRequest = new BorrowRequestDto
            {
                BookId = bookId,
                username = username!,
                BorrowDate = System.DateTime.UtcNow,
                Status = "Pending"
            };

            await _borrowRequestRepository.CreateRequestAsync(borrowRequest);

            await _hubContext.Clients.Group("Admins")
                .SendAsync("ReceiveNotification", $"New borrow request from {username} for book ID: {bookId}");

            return Ok(new { message = "Borrow request submitted successfully" });
        }

        [Authorize]
        [HttpPost("return/{bookId}")]
        public async Task<IActionResult> ReturnBook(int bookId)
        {
            var userEmail = User.Identity?.Name;
            var book = await _dbContext.Books.FindAsync(bookId);
            if (book == null) return NotFound();

            book.IsAvailable = true;
            await _dbContext.SaveChangesAsync();

            await _hubContext.Clients.Group("Admins")
                .SendAsync("ReceiveNotification", $"Book returned: {book.Title}");

            await _hubContext.Clients.User(userEmail)
                .SendAsync("ReceiveNotification", $"You returned the book: {book.Title}");

            return Ok(new { message = "Book returned successfully" });
        }
    }
}
