using System;

namespace Salon.Core.Entities
{
    public class WorkingHours
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsWorking { get; set; }

        // Навигационные свойства
        public virtual Master Master { get; set; }
    }
}