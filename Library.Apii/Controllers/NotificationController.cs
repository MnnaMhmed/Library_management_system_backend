using Microsoft.AspNetCore.Mvc;
using Library.Application.Interfaces;
using Library.Application.DTOs;

namespace Library.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationRepository _notificationRepo;

        public NotificationController(INotificationRepository notificationRepo)
        {
            _notificationRepo = notificationRepo;
        }

        [HttpGet ("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var notifications = await _notificationRepo.GetAllNotificationsAsync();
            return Ok(notifications);
        }

        [HttpPost("Send")]
        public async Task<IActionResult> Send([FromBody] NotificationDto dto)
        {
            var result = await _notificationRepo.SendNotificationAsync(dto);
            return Ok(result);
        }
    }
}
