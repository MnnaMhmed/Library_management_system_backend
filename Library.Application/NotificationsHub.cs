using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Library.Infrastructure.Hubs
{
    public class NotificationHub : Hub
    {
        // إرسال إشعار لكل المتصلين
        public async Task SendNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }

        // إرسال إشعار لكل الـ Admins
        public async Task SendNotificationToAdmins(string message)
        {
            await Clients.Group("Admins").SendAsync("ReceiveNotification", message);
        }

        // إرسال إشعار لمستخدم واحد
        public async Task SendNotificationToUser(string userEmail, string message)
        {
            await Clients.User(userEmail).SendAsync("ReceiveNotification", message);
        }

        // عند الاتصال نتحقق لو المستخدم Admin نضيفه لمجموعة Admins
        public override async Task OnConnectedAsync()
        {
            var email = Context.User?.Identity?.Name;

            if (email != null && email.StartsWith("admin@"))
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");

            await base.OnConnectedAsync();
        }
    }
}
