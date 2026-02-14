using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs;
using System.Threading.Tasks;
using Library.Application.Interfaces;

namespace Library.Application.Services
{
 
        public class BorrowRequestService
        {
            private readonly IBorrowRequestRepository _borrowRepository;

            public BorrowRequestService(IBorrowRequestRepository borrowRepository)
            {
                _borrowRepository = borrowRepository;
            }

            public async Task<IEnumerable<BorrowRequestDto>> GetAllAsync()
            {
                return await _borrowRepository.GetAllRequestsAsync();
            }

            public async Task<bool> CreateAsync(BorrowRequestDto dto)
            {
                return await _borrowRepository.CreateRequestAsync( dto);
            }

            public async Task<bool> ApproveAsync(int id)
            {
                return await _borrowRepository.ApproveRequestAsync(id);
            }

            public async Task<bool> RejectAsync(int id)
            {
                return await _borrowRepository.RejectRequestAsync(id);
            }
        }
    }


