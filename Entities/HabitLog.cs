using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LevelUpBackend.Entities
{
    [Table("HabitLogs")]
    [Index(nameof(HabitId), nameof(LogDate))]
    [Index(nameof(UserId), nameof(LogDate))]
    public class HabitLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HabitLogId { get; set; }

        [Required]
        [ForeignKey(nameof(Habit))]
        public int HabitId { get; set; }

        [Required]
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime LogDate { get; set; }

        [Required]
        public bool IsCompleted { get; set; } = false;

        public int? IntensityLevel { get; set; } // 1-5 scale (optional)

        [MaxLength(500)]
        public string Notes { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual Habit Habit { get; set; }
        public virtual User User { get; set; }
    }
}