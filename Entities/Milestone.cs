using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LevelUpBackend.Entities
{
    [Table("Milestones")]
    [Index(nameof(GoalId), nameof(DisplayOrder))]
    public class Milestone
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MilestoneId { get; set; }

        [Required]
        [ForeignKey(nameof(Goal))]
        public int GoalId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime TargetDate { get; set; }

        [Required]
        public bool IsCompleted { get; set; } = false;

        public DateTime? CompletedAt { get; set; }

        public int DisplayOrder { get; set; } = 0;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual Goal Goal { get; set; }
    }
}