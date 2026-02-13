using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{
    public class CreateMilestoneDto
    {
        public int GoalId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime TargetDate { get; set; }
        public int DisplayOrder { get; set; } = 0;
    }
}