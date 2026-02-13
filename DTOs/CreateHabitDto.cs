using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{
    public class CreateHabitDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Category { get; set; } = string.Empty;
        public string HabitType { get; set; } = string.Empty; 
        public string Frequency { get; set; } = string.Empty;  
        public TimeSpan? PreferredTime { get; set; }
        public string? Color { get; set; }
        public int TargetCount { get; set; } = 1;
        public int DisplayOrder { get; set; } = 0;
    }
}