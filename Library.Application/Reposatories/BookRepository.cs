using Library.Application.DTOs;
using Library.Application.Interfaces;
using Library.Domain.Entities;
using Library.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Library.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly List<BookDto> _books = new();
        private readonly LibraryDbContext _dbContext;

        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            return await Task.FromResult(_books);
        }

        public async Task<BookDto?> GetByIdAsync(int id)
        {
            return await Task.FromResult(_books.FirstOrDefault(b => b.Id == id));
        }

        

            public BookRepository(LibraryDbContext dbContext)
            {
                _dbContext = dbContext;
            }

            public async Task<bool> AddBookAsync(BookDto dto)
            {
                var book = new Book
                {
                    Title = dto.Title,
                    Author = dto.Author,
                    catid = dto.CategoryId,
                    IsAvailable = true
                };

                _dbContext.Books.Add(book);
                await _dbContext.SaveChangesAsync(); 
                return true;
            }
        

        public async Task<bool> UpdateBookAsync(BookDto book)
        {
            var existing = _books.FirstOrDefault(b => b.Id == book.Id);
            if (existing == null) return false;

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.CategoryId = book.CategoryId;
            existing.IsAvailable = book.IsAvailable;
            return await Task.FromResult(true);
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) return false;

            _books.Remove(book);
            return await Task.FromResult(true);
        }
        public async Task<IEnumerable<BookDto>> GetBooksByCategoryAsync(int categoryId)
        {
            var result = _books.Where(b => b.CategoryId == categoryId);
            return await Task.FromResult(result);
        }

    }
}
