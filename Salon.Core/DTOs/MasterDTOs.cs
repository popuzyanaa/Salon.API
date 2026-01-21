using System.Collections.Generic;
using System;

namespace Salon.Core.DTOs
{
    public class MasterDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Specialization { get; set; }
        public decimal Rating { get; set; }
        public int ReviewsCount { get; set; }
        public string Color { get; set; }
        public bool IsActive { get; set; }
        public List<ServiceDto> Services { get; set; } = new();
        public List<WorkingHoursDto> WorkingHours { get; set; } = new();
    }

    public class WorkingHoursDto
    {
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsWorking { get; set; }
    }
}