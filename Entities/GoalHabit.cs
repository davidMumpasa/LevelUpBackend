using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LevelUpBackend.Entities
{
    [Table("GoalHabits")]
    [Index(nameof(GoalId), nameof(HabitId), IsUnique = true)]
    public class GoalHabit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GoalHabitId { get; set; }

        [Required]
        [ForeignKey(nameof(Goal))]
        public int GoalId { get; set; }

        [Required]
        [ForeignKey(nameof(Habit))]
        public int HabitId { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual Goal Goal { get; set; }
        public virtual Habit Habit { get; set; }
    }
}