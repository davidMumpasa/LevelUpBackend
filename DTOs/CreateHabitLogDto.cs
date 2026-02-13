using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{
    public class CreateHabitLogDto
    {
        public int HabitId { get; set; }
        public int UserId { get; set; }
        public DateTime LogDate { get; set; }
        public bool IsCompleted { get; set; } = true;
        public int? IntensityLevel { get; set; }
        public string? Notes { get; set; }
    }
}