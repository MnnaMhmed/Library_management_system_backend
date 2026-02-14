using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Application.DTOs;
namespace Library.Application.Interfaces
{


   
        public interface INotificationRepository
        {
            Task<IEnumerable<NotificationDto>> GetAllNotificationsAsync();

            Task<bool> SendNotificationAsync(NotificationDto notification);

        }
    }


