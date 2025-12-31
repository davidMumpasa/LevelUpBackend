using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LevelUpBackend.Entities
{
    [Table("Achievements")]
    [Index(nameof(Category))]
    public class Achievement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AchievementId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [MaxLength(200)]
        public string BadgeIcon { get; set; }

        [Required]
        [MaxLength(50)]
        public string Category { get; set; }

        [Required]
        public int RequiredCount { get; set; } // e.g., 7 days streak

        [Required]
        public int PointsValue { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual ICollection<UserAchievement> UserAchievements { get; set; }
    }
}