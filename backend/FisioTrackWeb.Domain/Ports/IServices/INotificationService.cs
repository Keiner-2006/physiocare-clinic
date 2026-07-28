namespace FisioTrackWeb.Domain.Ports.IServices
{
    public interface INotificationService
    {
        Task NotifyNewAppointmentAsync(string message);
        Task NotifyUserAsync(string userId, string message);
    }
}
