using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{public class UpdateHabitDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Color { get; set; }
        public bool? IsActive { get; set; }
        public int? DisplayOrder { get; set; }
        public TimeSpan? PreferredTime { get; set; }
    }
}