using Salon.Core.Enums;
using System;

namespace Salon.Core.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string RelatedEntity { get; set; } // "booking", "system", "promo"
        public int? RelatedEntityId { get; set; }

        // Навигационные свойства
        public virtual User User { get; set; }

        public Notification()
        {
            CreatedAt = DateTime.UtcNow;
            IsRead = false;
        }
    }
}