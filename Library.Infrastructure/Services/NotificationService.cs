using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.Interfaces;
using Library.Application.DTOs;

namespace Library.Application.Services
{
   

    
        public class NotificationService
        {
            private readonly INotificationRepository _notificationRepo;

            public NotificationService(INotificationRepository notificationRepo)
            {
                _notificationRepo = notificationRepo;
            }

            public async Task<IEnumerable<NotificationDto>> GetAllNotificationsAsync(NotificationDto dto)
            {
                return await _notificationRepo.GetAllNotificationsAsync();
            }

            public async Task<bool> SendNotificationAsync(NotificationDto notification)
            {
                return await _notificationRepo.SendNotificationAsync(notification);
            }
        }
    }


