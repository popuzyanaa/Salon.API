using Salon.Core.Enums;
using System;

namespace Salon.Core.DTOs
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string RelatedEntity { get; set; }
        public int? RelatedEntityId { get; set; }
    }
}