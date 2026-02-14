using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs;
using Library.Application.Interfaces;
namespace Library.Application.Services
{
 

        public class BookService
        {
            private readonly IBookRepository _bookRepository;

            public BookService(IBookRepository bookRepository)
            {
                _bookRepository = bookRepository;
            }

            public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
            {
                return await _bookRepository.GetAllBooksAsync();
            }

            public async Task<BookDto?> GetBookByIdAsync(int id)
            {
                return await _bookRepository.GetByIdAsync(id);
            }

            public async Task<bool> AddBookAsync(BookDto book)
            {
                return await _bookRepository.AddBookAsync(book);
            }

            public async Task<bool> DeleteBookAsync(int id)
            {
                return await _bookRepository.DeleteBookAsync(id);
            }
        }
    
}
