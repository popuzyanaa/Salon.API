using Salon.Core.Entities;
using Salon.Core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Salon.Core.Enums;

namespace Salon.Core.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task<Notification> CreateNotificationAsync(int userId, string title, string message,
            NotificationType type, string relatedEntity = null, int? relatedEntityId = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                RelatedEntity = relatedEntity,
                RelatedEntityId = relatedEntityId,
                CreatedAt = DateTime.UtcNow
            };

            return await _notificationRepository.AddAsync(notification);
        }

        public async Task<List<Notification>> GetUserNotificationsAsync(int userId, bool unreadOnly = false)
        {
            return await _notificationRepository.GetUserNotificationsAsync(userId, unreadOnly);
        }

        public async Task MarkAsReadAsync(int notificationId, int userId)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId);
            if (notification != null && notification.UserId == userId)
            {
                await _notificationRepository.MarkAsReadAsync(notificationId);
            }
        }

        public async Task MarkAllAsReadAsync(int userId)
        {
            await _notificationRepository.MarkAllAsReadAsync(userId);
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _notificationRepository.GetUnreadCountAsync(userId);
        }
    }
}