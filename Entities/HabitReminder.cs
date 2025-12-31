using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LevelUpBackend.Entities
{
    [Table("HabitReminders")]
    [Index(nameof(HabitId))]
    public class HabitReminder
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HabitReminderId { get; set; }

        [Required]
        [ForeignKey(nameof(Habit))]
        public int HabitId { get; set; }

        [Required]
        [Column(TypeName = "time")]
        public TimeSpan ReminderTime { get; set; }

        [MaxLength(20)]
        public string DaysOfWeek { get; set; } // "1,2,3,4,5" for Mon-Fri

        [Required]
        public bool IsEnabled { get; set; } = true;

        [MaxLength(200)]
        public string ReminderMessage { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual Habit Habit { get; set; }
    }
}