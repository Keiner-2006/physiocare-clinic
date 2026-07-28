using Microsoft.AspNetCore.SignalR;

namespace FisioTrackWeb.Hub
{
    public class NotificacionesHub : Hub
    {
        public async Task NotifyUserAsync(string email, string mensaje, string tipo = "info")
        {
            // Envía mensaje al usuario específico usando su email como identificador
            await Clients.User(email).SendAsync("RecibirNotificacion", new 
            {
                mensaje = mensaje,
                tipo = tipo,
                fecha = DateTime.UtcNow
            });
        }

        public async Task NotifyRoleAsync(string rolNombre, string mensaje, string tipo = "info")
        {
            // Envía mensaje a todos los usuarios con un rol específico
            await Clients.Group(rolNombre).SendAsync("RecibirNotificacion", new 
            {
                mensaje = mensaje,
                tipo = tipo,
                fecha = DateTime.UtcNow
            });
        }

        public async Task BroadcastNotificacion(string mensaje, string tipo = "info")
        {
            // Envía notificación a todos los clientes conectados
            await Clients.All.SendAsync("RecibirNotificacion", new 
            {
                mensaje = mensaje,
                tipo = tipo,
                fecha = DateTime.UtcNow
            });
        }

        public override async Task OnConnectedAsync()
        {
            // Cuando un usuario se conecta, se puede agregar a un grupo según su rol
            // Esto se configura desde el cliente al pasar el rol al conectar
            await base.OnConnectedAsync();
        }

        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }
    }
}
