using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{
     public class UpdateGoalDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; } 
        public int? ProgressPercentage { get; set; }
        public DateTime? TargetDate { get; set; }
    }
}