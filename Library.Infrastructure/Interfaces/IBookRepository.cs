using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.Interfaces;
using Library.Application.DTOs;

namespace Library.Application.Interfaces
{
   
        public interface IBookRepository
        {
            Task<IEnumerable<BookDto>> GetAllBooksAsync();
            Task<BookDto?> GetByIdAsync(int id);
            Task<bool> AddBookAsync(BookDto bookDto);
            Task<bool> UpdateBookAsync(BookDto bookDto);
            Task<bool> DeleteBookAsync(int id);
            Task<IEnumerable<BookDto>> GetBooksByCategoryAsync(int categoryId);
        }
    }


