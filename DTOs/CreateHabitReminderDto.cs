using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{
    public class CreateHabitReminderDto
    {
        public int HabitId { get; set; }
        public TimeSpan ReminderTime { get; set; }
        public string? DaysOfWeek { get; set; }  // "1,2,3,4,5" for Mon-Fri
        public string? ReminderMessage { get; set; }
    }
}