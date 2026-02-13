using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{
    public class CreateGoalHabitDto
    {
        public int GoalId { get; set; }
        public int HabitId { get; set; }
    }
}