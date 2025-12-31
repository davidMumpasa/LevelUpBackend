using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LevelUpBackend.Entities
{
    [Table("Goals")]
    [Index(nameof(UserId), nameof(Status))]
    public class Goal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GoalId { get; set; }

        [Required]
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [MaxLength(2000)]
        public string Description { get; set; }

        [MaxLength(50)]
        public string Category { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime StartDate { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime TargetDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "InProgress"; // "InProgress", "Completed", "Abandoned"

        [Range(0, 100)]
        public int ProgressPercentage { get; set; } = 0;

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CompletedAt { get; set; }

        // Navigation Properties
        public virtual User User { get; set; }
        public virtual ICollection<Milestone> Milestones { get; set; }
        public virtual ICollection<GoalHabit> GoalHabits { get; set; }
    }
}