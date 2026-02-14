using Library.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.Application.Interfaces
{
    public interface IBorrowRequestRepository
    {
        Task<IEnumerable<BorrowRequestDto>> GetAllRequestsAsync();
        Task<BorrowRequestDto?> GetByNameAsync(string name);
        //Task<IEnumerable<BorrowRequestDto>> GetRequestsByStatusAsync(string status);

        Task<bool> CreateRequestAsync(BorrowRequestDto request);
        Task<bool> ApproveRequestAsync(int id);
        Task<bool> RejectRequestAsync(int id);
    }
}
