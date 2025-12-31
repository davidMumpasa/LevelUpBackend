using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LevelUpBackend.Entities
{
    [Table("Habits")]
    [Index(nameof(UserId), nameof(IsActive))]
    public class Habit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HabitId { get; set; }

        [Required]
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [Required]
        [MaxLength(50)]
        public string Category { get; set; } // "Physical", "Mental", "Productivity", "Social"

        [Required]
        [MaxLength(20)]
        public string HabitType { get; set; } // "Build" or "Break"

        [Required]
        [MaxLength(20)]
        public string Frequency { get; set; } // "Daily", "Weekly", "Custom"

        [Column(TypeName = "time")]
        public TimeSpan? PreferredTime { get; set; }

        [MaxLength(20)]
        public string Color { get; set; } // For UI display

        public int TargetCount { get; set; } = 1; // How many times per period

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int DisplayOrder { get; set; } = 0;

        // Navigation Properties
        public virtual User User { get; set; }
        public virtual ICollection<HabitLog> HabitLogs { get; set; }
        public virtual ICollection<HabitReminder> HabitReminders { get; set; }
        public virtual ICollection<GoalHabit> GoalHabits { get; set; }
    }
}