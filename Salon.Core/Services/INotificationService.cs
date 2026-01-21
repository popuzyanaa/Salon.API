using Salon.Core.Entities;
using Salon.Core.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Salon.Core.Services
{
    public interface INotificationService
    {
        Task<Notification> CreateNotificationAsync(int userId, string title, string message,
            NotificationType type, string relatedEntity = null, int? relatedEntityId = null);
        Task<List<Notification>> GetUserNotificationsAsync(int userId, bool unreadOnly = false);
        Task MarkAsReadAsync(int notificationId, int userId);
        Task MarkAllAsReadAsync(int userId);
        Task<int> GetUnreadCountAsync(int userId);
    }
}