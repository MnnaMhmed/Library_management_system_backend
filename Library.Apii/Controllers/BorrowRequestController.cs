using Library.Application.Interfaces;
using Library.Application.DTOs;
using Library.Infrastructure.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Library.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowRequestController : ControllerBase
    {
        private readonly IBorrowRequestRepository _borrowRepo;
        private readonly IHubContext<NotificationHub> _hubContext;

        public BorrowRequestController(IBorrowRequestRepository borrowRepo, IHubContext<NotificationHub> hubContext)
        {
            _borrowRepo = borrowRepo;
            _hubContext = hubContext;
        }

        //[Authorize(Roles = "Admin")]
        //[HttpGet("pending")]
        //public async Task<IActionResult> GetPendingRequests()
        //{
        //    var pending = await _borrowRepo.GetRequestsByStatusAsync("Pending");
        //    return Ok(pending);
        //}

        [Authorize]
        [HttpGet("history")]
        public async Task<IActionResult> GetUserHistory()
        {
            var userEmail = User.Identity?.Name;
            var history = await _borrowRepo.GetByNameAsync(userEmail!);
            return Ok(history);
        }

        [Authorize]
        [HttpPost("create")]
        public async Task<IActionResult> CreateRequest([FromBody] BorrowRequestDto dto)
        {
            var result = await _borrowRepo.CreateRequestAsync(dto);

            await _hubContext.Clients.Group("Admins")
                .SendAsync("ReceiveNotification", $"New borrow request from {dto.username} for book ID: {dto.BookId}");

            return Ok(new { message = "Borrow request created successfully", result });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("approve/{id}")]
        public async Task<IActionResult> Approve(int id)
        {
            var result = await _borrowRepo.ApproveRequestAsync(id);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("reject/{id}")]
        public async Task<IActionResult> Reject(int id)
        {
            var result = await _borrowRepo.RejectRequestAsync(id);
            return Ok(result);
        }
    }
}
