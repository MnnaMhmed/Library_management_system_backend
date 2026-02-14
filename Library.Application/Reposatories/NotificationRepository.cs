using Library.Application.DTOs;
using Library.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Library.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly List<NotificationDto> _notifications = new();

        public async Task<IEnumerable<NotificationDto>> GetAllNotificationsAsync()
        {
            return await Task.FromResult(_notifications);
        }

        public async Task<bool> SendNotificationAsync(NotificationDto notification)
        {
            _notifications.Add(notification);
            return await Task.FromResult(true);
        }
    }
}
