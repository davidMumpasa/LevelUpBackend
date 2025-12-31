using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;


namespace LevelUpBackend.Entities
{
    [Table("UserAchievements")]
    [Index(nameof(UserId), nameof(AchievementId), IsUnique = true)]
    public class UserAchievement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserAchievementId { get; set; }

        [Required]
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        [Required]
        [ForeignKey(nameof(Achievement))]
        public int AchievementId { get; set; }

        [Required]
        public DateTime UnlockedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public bool IsViewed { get; set; } = false;

        // Navigation Properties
        public virtual User User { get; set; }
        public virtual Achievement Achievement { get; set; }
    }
}