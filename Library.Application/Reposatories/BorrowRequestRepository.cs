using Library.Application.DTOs;
using Library.Application.Interfaces;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Library.Infrastructure.Repositories
{
    public class BorrowRequestRepository : IBorrowRequestRepository
    {
        private readonly List<BorrowRequestDto> _requests = new();
        private readonly LibraryDbContext _dbContext;
        public async Task<IEnumerable<BorrowRequestDto>> GetAllRequestsAsync()
        {
            return await Task.FromResult(_requests);
        }

        public async Task<BorrowRequestDto?> GetByNameAsync(string name)
        {
            return await Task.FromResult(_requests.FirstOrDefault(r => r.username== name));
        }

        public async Task<bool> CreateRequestAsync(BorrowRequestDto request)
        {
            _requests.Add(request);
            return await Task.FromResult(true);
        }
        //public async Task<IEnumerable<BorrowRequestDto>> GetRequestsByStatusAsync(string status)
        //{
        //    return await _dbContext.BorrowRequests
        //        .Where(b => b.Status == status)
        //        .Select(b => new BorrowRequestDto
        //        {
        //            Id = b.Id,
        //            BookId = b.BookId,
        //            username = b.username,
        //            BorrowDate = b.BorrowDate,
        //            Status = b.Status
        //        })
        public async Task<bool> ApproveRequestAsync(int id)
        {
            var request = _requests.FirstOrDefault(r => r.Id == id);
            if (request == null) return false;

            request.Status = "Approved";
            return await Task.FromResult(true);
        }

        public async Task<bool> RejectRequestAsync(int id)
        {
            var request = _requests.FirstOrDefault(r => r.Id == id);
            if (request == null) return false;

            request.Status = "Rejected";
            return await Task.FromResult(true);
        }
    }
}
