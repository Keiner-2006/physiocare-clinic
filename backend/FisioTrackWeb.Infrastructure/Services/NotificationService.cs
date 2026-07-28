using FisioTrackWeb.Domain.Ports.IServices;
using FisioTrackWeb.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace FisioTrackWeb.Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificacionesHub> _hubContext;

        public NotificationService(IHubContext<NotificacionesHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyNewAppointmentAsync(string message)
        {
            await _hubContext.Clients.All.SendAsync("Notificaciones", message);
        }

        public async Task NotifyUserAsync(string userId, string message)
        {
            await _hubContext.Clients.User(userId).SendAsync("Notificaciones", message);
        }
    }
}
