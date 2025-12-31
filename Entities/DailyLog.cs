using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LevelUpBackend.Entities
{
    [Table("DailyLogs")]
    [Index(nameof(UserId), nameof(LogDate), IsUnique = true)]
    public class DailyLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DailyLogId { get; set; }

        [Required]
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime LogDate { get; set; }

        [MaxLength(50)]
        public string MorningMood { get; set; } // "Happy", "Neutral", "Sad"

        [Range(1, 5)]
        public int? EnergyLevel { get; set; } // 1-5 scale

        [Range(1, 5)]
        public int? StressLevel { get; set; } // 1-5 scale

        [MaxLength(1000)]
        public string Gratitude { get; set; }

        [MaxLength(1000)]
        public string WinOfTheDay { get; set; }

        [MaxLength(1000)]
        public string LessonLearned { get; set; }

        [MaxLength(1000)]
        public string TomorrowIntention { get; set; }

        [Range(1, 5)]
        public int? SleepQuality { get; set; } // 1-5 scale

        [Column(TypeName = "decimal(4,2)")]
        public decimal? SleepHours { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual User User { get; set; }
    }
}