using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{
    public class UpdateHabitReminderDto
    {
        public TimeSpan ReminderTime { get; set; }
        public string? DaysOfWeek { get; set; }
        public bool IsEnabled { get; set; }
        public string? ReminderMessage { get; set; }
    }
}