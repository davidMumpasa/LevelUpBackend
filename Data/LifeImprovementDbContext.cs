using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using LevelUpBackend.Entities;

namespace LevelUpBackend.Data
{
    public class LifeImprovementDbContext : DbContext
    {
        public LifeImprovementDbContext(DbContextOptions<LifeImprovementDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Habit> Habits { get; set; }
        public DbSet<HabitLog> HabitLogs { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<Milestone> Milestones { get; set; }
        public DbSet<DailyLog> DailyLogs { get; set; }
        public DbSet<HabitReminder> HabitReminders { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<UserAchievement> UserAchievements { get; set; }
        public DbSet<GoalHabit> GoalHabits { get; set; }
        public DbSet<MotivationalContent> MotivationalContents { get; set; }
        public DbSet<UserProgress> UserProgresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -------------------
            // User Configuration
            // -------------------
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
            });

            // -------------------
            // Habit Configuration
            // -------------------
            modelBuilder.Entity<Habit>(entity =>
            {
                entity.HasKey(e => e.HabitId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.HasOne(e => e.User)
                      .WithMany(u => u.Habits)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // -------------------
            // HabitLog Configuration
            // -------------------
            modelBuilder.Entity<HabitLog>(entity =>
            {
                entity.HasKey(e => e.HabitLogId);

                entity.HasOne(e => e.Habit)
                      .WithMany(h => h.HabitLogs)
                      .HasForeignKey(e => e.HabitId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.HabitLogs) // Add a collection in User: ICollection<HabitLog> HabitLogs
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.NoAction); // Prevent multiple cascade paths

                entity.HasIndex(e => new { e.HabitId, e.LogDate });
            });

            // -------------------
            // Goal Configuration
            // -------------------
            modelBuilder.Entity<Goal>(entity =>
            {
                entity.HasKey(e => e.GoalId);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.HasOne(e => e.User)
                      .WithMany(u => u.Goals)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // -------------------
            // Milestone Configuration
            // -------------------
            modelBuilder.Entity<Milestone>(entity =>
            {
                entity.HasKey(e => e.MilestoneId);
                entity.HasOne(e => e.Goal)
                      .WithMany(g => g.Milestones)
                      .HasForeignKey(e => e.GoalId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // -------------------
            // DailyLog Configuration
            // -------------------
            modelBuilder.Entity<DailyLog>(entity =>
            {
                entity.HasKey(e => e.DailyLogId);
                entity.HasOne(e => e.User)
                      .WithMany(u => u.DailyLogs)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => new { e.UserId, e.LogDate }).IsUnique();
            });

            // -------------------
            // GoalHabit Configuration (Many-to-Many)
            // -------------------
            modelBuilder.Entity<GoalHabit>(entity =>
            {
                entity.HasKey(e => e.GoalHabitId);
                entity.HasOne(e => e.Goal)
                      .WithMany(g => g.GoalHabits)
                      .HasForeignKey(e => e.GoalId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Habit)
                      .WithMany(h => h.GoalHabits)
                      .HasForeignKey(e => e.HabitId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // -------------------
            // UserAchievement Configuration
            // -------------------
            modelBuilder.Entity<UserAchievement>(entity =>
            {
                entity.HasKey(e => e.UserAchievementId);
                entity.HasOne(e => e.User)
                      .WithMany(u => u.UserAchievements)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.NoAction); // Prevent multiple cascade paths

                entity.HasOne(e => e.Achievement)
                      .WithMany(a => a.UserAchievements)
                      .HasForeignKey(e => e.AchievementId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // -------------------
            // UserProgress Configuration
            // -------------------
            modelBuilder.Entity<UserProgress>(entity =>
            {
                entity.HasKey(e => e.UserProgressId);
                entity.HasOne(e => e.User)
                      .WithOne(u => u.UserProgress)
                      .HasForeignKey<UserProgress>(e => e.UserId)
                      .OnDelete(DeleteBehavior.NoAction); // Prevent multiple cascade paths
                entity.HasIndex(e => e.UserId).IsUnique();
            });
        }
    }
}
