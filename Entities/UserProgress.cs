using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;


namespace LevelUpBackend.Entities
{
    [Table("UserProgresses")]
    [Index(nameof(UserId), IsUnique = true)]
    public class UserProgress
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserProgressId { get; set; }

        [Required]
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        public int TotalPoints { get; set; } = 0;

        public int CurrentLevel { get; set; } = 1;

        public int CurrentStreak { get; set; } = 0;

        public int LongestStreak { get; set; } = 0;

        public int TotalHabitsCompleted { get; set; } = 0;

        public int TotalGoalsCompleted { get; set; } = 0;

        [Required]
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [JsonIgnore]
        public virtual User User { get; set; }
    }
}