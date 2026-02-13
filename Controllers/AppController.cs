using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LevelUpBackend.Data;
using LevelUpBackend.Entities;
using LevelUpBackend.DTOs;

namespace LevelUpBackend.Controllers
{
    [ApiController]
    [Route("api")]
    public class AppController : ControllerBase
    {
        private readonly LifeImprovementDbContext _context;

        public AppController(LifeImprovementDbContext context)
        {
            _context = context;
        }

        // ========================= LOGIN =========================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.PasswordHash))
            {
                return BadRequest(new { message = "Email and password are required." });
            }

            // Find user by email
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            // NOTE: In production, passwords should be hashed and verified securely
            if (user.PasswordHash != request.PasswordHash)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            // Optional: You can return a token for authentication here
            // For simplicity, we just return user info
            return Ok(new
            {
                user.UserId,
                user.FirstName,
                user.LastName,
                user.Email,
                user.TimeZone,
                user.MotivationStyle,
                user.IsMorningPerson
            });
        }


        // ========================= USERS =========================

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(await _context.Users.ToListAsync());
        }

        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.UserProgress)
                .Include(u => u.UserAchievements)
                    .ThenInclude(ua => ua.Achievement)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost("users")]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            Console.WriteLine("=== Incoming User Data ===");
            Console.WriteLine($"Email: {user.Email}");
            Console.WriteLine($"FirstName: {user.FirstName}");
            Console.WriteLine($"LastName: {user.LastName}");
            Console.WriteLine($"TimeZone: {user.TimeZone}");
            Console.WriteLine($"IsMorningPerson: {user.IsMorningPerson}");
            Console.WriteLine($"MotivationStyle: {user.MotivationStyle}");
            Console.WriteLine("==========================");

            user.CreatedAt = DateTime.UtcNow;
            user.IsActive = true;
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Auto-create UserProgress for new user
            var progress = new UserProgress
            {
                UserId = user.UserId,
                TotalPoints = 0,
                CurrentLevel = 1,
                CurrentStreak = 0,
                LongestStreak = 0,
                TotalHabitsCompleted = 0,
                TotalGoalsCompleted = 0,
                LastUpdated = DateTime.UtcNow
            };
            _context.UserProgresses.Add(progress);
            await _context.SaveChangesAsync();

            return Ok(user);
        }

        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            if (dto.FirstName != null) user.FirstName = dto.FirstName;
            if (dto.LastName != null) user.LastName = dto.LastName;
            if (dto.TimeZone != null) user.TimeZone = dto.TimeZone;
            if (dto.MotivationStyle != null) user.MotivationStyle = dto.MotivationStyle;
            if (dto.IsMorningPerson.HasValue) user.IsMorningPerson = dto.IsMorningPerson.Value;

            await _context.SaveChangesAsync();
            return Ok(user);
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            // Find the user by ID
            var user = await _context.Users
                .Include(u => u.UserProgress) 
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
                return NotFound(new { message = "User not found" });

            // Remove related UserProgress first if it exists
            if (user.UserProgress != null)
            {
                _context.UserProgresses.Remove(user.UserProgress);
            }

            // Remove the user
            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return Ok(new { message = $"User with ID {id} deleted successfully." });
        }


        // ========================= HABITS =========================

        [HttpGet("habits")]
        public async Task<IActionResult> GetHabits([FromQuery] int? userId, [FromQuery] bool? isActive)
        {
            var query = _context.Habits.AsQueryable();

            if (userId.HasValue) query = query.Where(h => h.UserId == userId.Value);
            if (isActive.HasValue) query = query.Where(h => h.IsActive == isActive.Value);

            var habits = await query.OrderBy(h => h.DisplayOrder).ToListAsync();
            return Ok(habits);
        }

        [HttpGet("habits/{id}")]
        public async Task<IActionResult> GetHabit(int id)
        {
            var habit = await _context.Habits
                .Include(h => h.HabitLogs)
                .Include(h => h.HabitReminders)
                .FirstOrDefaultAsync(h => h.HabitId == id);

            if (habit == null) return NotFound();
            return Ok(habit);
        }

        [HttpPost("habits")]
        public async Task<IActionResult> CreateHabit([FromBody] CreateHabitDto dto)
        {
            var habit = new Habit
            {
                UserId = dto.UserId,
                Name = dto.Name,
                Description = dto.Description,
                Category = dto.Category,
                HabitType = dto.HabitType,
                Frequency = dto.Frequency,
                PreferredTime = dto.PreferredTime,
                Color = dto.Color,
                TargetCount = dto.TargetCount,
                DisplayOrder = dto.DisplayOrder,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Habits.Add(habit);
            await _context.SaveChangesAsync();
            return Ok(habit);
        }

        [HttpPut("habits/{id}")]
        public async Task<IActionResult> UpdateHabit(int id, [FromBody] UpdateHabitDto dto)
        {
            var habit = await _context.Habits.FindAsync(id);
            if (habit == null) return NotFound();

            if (dto.Name != null) habit.Name = dto.Name;
            if (dto.Description != null) habit.Description = dto.Description;
            if (dto.Category != null) habit.Category = dto.Category;
            if (dto.Color != null) habit.Color = dto.Color;
            if (dto.IsActive.HasValue) habit.IsActive = dto.IsActive.Value;
            if (dto.DisplayOrder.HasValue) habit.DisplayOrder = dto.DisplayOrder.Value;
            if (dto.PreferredTime.HasValue) habit.PreferredTime = dto.PreferredTime.Value;

            await _context.SaveChangesAsync();
            return Ok(habit);
        }

        [HttpDelete("habits/{id}")]
        public async Task<IActionResult> DeleteHabit(int id)
        {
            var habit = await _context.Habits.FindAsync(id);
            if (habit == null) return NotFound();

            // Soft delete
            habit.IsActive = false;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Habit deactivated successfully" });
        }

        // ========================= HABIT LOGS =========================

        [HttpGet("habit-logs")]
        public async Task<IActionResult> GetHabitLogs([FromQuery] int? habitId, [FromQuery] int? userId,
            [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var query = _context.HabitLogs.AsQueryable();

            if (habitId.HasValue) query = query.Where(l => l.HabitId == habitId.Value);
            if (userId.HasValue) query = query.Where(l => l.UserId == userId.Value);
            if (from.HasValue) query = query.Where(l => l.LogDate >= from.Value);
            if (to.HasValue) query = query.Where(l => l.LogDate <= to.Value);

            return Ok(await query.OrderByDescending(l => l.LogDate).ToListAsync());
        }

        [HttpPost("habit-logs")]
        public async Task<IActionResult> CreateHabitLog([FromBody] CreateHabitLogDto dto)
        {
            // Check for existing log on same date
            var existing = await _context.HabitLogs
                .FirstOrDefaultAsync(l => l.HabitId == dto.HabitId && l.LogDate == dto.LogDate.Date);

            if (existing != null)
            {
                existing.IsCompleted = dto.IsCompleted;
                existing.Notes = dto.Notes;
                existing.IntensityLevel = dto.IntensityLevel;
                await _context.SaveChangesAsync();
                await UpdateUserProgressAsync(dto.UserId);
                return Ok(existing);
            }

            var log = new HabitLog
            {
                HabitId = dto.HabitId,
                UserId = dto.UserId,
                LogDate = dto.LogDate.Date,
                IsCompleted = dto.IsCompleted,
                Notes = dto.Notes,
                IntensityLevel = dto.IntensityLevel,
                CreatedAt = DateTime.UtcNow
            };

            _context.HabitLogs.Add(log);
            await _context.SaveChangesAsync();
            await UpdateUserProgressAsync(dto.UserId);

            return Ok(log);
        }

        // ========================= HABIT REMINDERS =========================

        [HttpGet("habit-reminders/{habitId}")]
        public async Task<IActionResult> GetHabitReminders(int habitId)
        {
            var reminders = await _context.HabitReminders
                .Where(r => r.HabitId == habitId)
                .ToListAsync();
            return Ok(reminders);
        }

        [HttpPost("habit-reminders")]
        public async Task<IActionResult> CreateHabitReminder([FromBody] CreateHabitReminderDto dto)
        {
            var reminder = new HabitReminder
            {
                HabitId = dto.HabitId,
                ReminderTime = dto.ReminderTime,
                DaysOfWeek = dto.DaysOfWeek,
                IsEnabled = true,
                ReminderMessage = dto.ReminderMessage,
                CreatedAt = DateTime.UtcNow
            };

            _context.HabitReminders.Add(reminder);
            await _context.SaveChangesAsync();
            return Ok(reminder);
        }

        [HttpPut("habit-reminders/{id}")]
        public async Task<IActionResult> UpdateHabitReminder(int id, [FromBody] UpdateHabitReminderDto dto)
        {
            var reminder = await _context.HabitReminders.FindAsync(id);
            if (reminder == null) return NotFound();

            reminder.ReminderTime = dto.ReminderTime;
            reminder.DaysOfWeek = dto.DaysOfWeek;
            reminder.IsEnabled = dto.IsEnabled;
            if (dto.ReminderMessage != null) reminder.ReminderMessage = dto.ReminderMessage;

            await _context.SaveChangesAsync();
            return Ok(reminder);
        }

        [HttpDelete("habit-reminders/{id}")]
        public async Task<IActionResult> DeleteHabitReminder(int id)
        {
            var reminder = await _context.HabitReminders.FindAsync(id);
            if (reminder == null) return NotFound();

            _context.HabitReminders.Remove(reminder);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Reminder deleted" });
        }

        // ========================= GOALS =========================

        [HttpGet("goals")]
        public async Task<IActionResult> GetGoals([FromQuery] int? userId, [FromQuery] string? status)
        {
            var query = _context.Goals.AsQueryable();

            if (userId.HasValue) query = query.Where(g => g.UserId == userId.Value);
            if (!string.IsNullOrEmpty(status)) query = query.Where(g => g.Status == status);

            var goals = await query
                .Include(g => g.Milestones)
                .Include(g => g.GoalHabits).ThenInclude(gh => gh.Habit)
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync();

            return Ok(goals);
        }

        [HttpGet("goals/{id}")]
        public async Task<IActionResult> GetGoal(int id)
        {
            var goal = await _context.Goals
                .Include(g => g.Milestones)
                .Include(g => g.GoalHabits).ThenInclude(gh => gh.Habit)
                .FirstOrDefaultAsync(g => g.GoalId == id);

            if (goal == null) return NotFound();
            return Ok(goal);
        }

        [HttpPost("goals")]
        public async Task<IActionResult> CreateGoal([FromBody] CreateGoalDto dto)
        {
            var goal = new Goal
            {
                UserId = dto.UserId,
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category,
                StartDate = dto.StartDate,
                TargetDate = dto.TargetDate,
                Status = "InProgress",
                ProgressPercentage = 0,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Goals.Add(goal);
            await _context.SaveChangesAsync();
            return Ok(goal);
        }

        [HttpPut("goals/{id}")]
        public async Task<IActionResult> UpdateGoal(int id, [FromBody] UpdateGoalDto dto)
        {
            var goal = await _context.Goals.FindAsync(id);
            if (goal == null) return NotFound();

            if (dto.Title != null) goal.Title = dto.Title;
            if (dto.Description != null) goal.Description = dto.Description;
            if (dto.Status != null)
            {
                goal.Status = dto.Status;
                if (dto.Status == "Completed") goal.CompletedAt = DateTime.UtcNow;
            }
            if (dto.ProgressPercentage.HasValue) goal.ProgressPercentage = dto.ProgressPercentage.Value;
            if (dto.TargetDate.HasValue) goal.TargetDate = dto.TargetDate.Value;

            await _context.SaveChangesAsync();
            return Ok(goal);
        }

        [HttpDelete("goals/{id}")]
        public async Task<IActionResult> DeleteGoal(int id)
        {
            var goal = await _context.Goals.FindAsync(id);
            if (goal == null) return NotFound();

            goal.IsActive = false;
            goal.Status = "Abandoned";
            await _context.SaveChangesAsync();
            return Ok(new { message = "Goal abandoned" });
        }

        // ========================= MILESTONES =========================

        [HttpGet("milestones/{goalId}")]
        public async Task<IActionResult> GetMilestones(int goalId)
        {
            var milestones = await _context.Milestones
                .Where(m => m.GoalId == goalId)
                .OrderBy(m => m.DisplayOrder)
                .ToListAsync();
            return Ok(milestones);
        }

        [HttpPost("milestones")]
        public async Task<IActionResult> CreateMilestone([FromBody] CreateMilestoneDto dto)
        {
            var milestone = new Milestone
            {
                GoalId = dto.GoalId,
                Title = dto.Title,
                Description = dto.Description,
                TargetDate = dto.TargetDate,
                IsCompleted = false,
                DisplayOrder = dto.DisplayOrder,
                CreatedAt = DateTime.UtcNow
            };

            _context.Milestones.Add(milestone);
            await _context.SaveChangesAsync();
            return Ok(milestone);
        }

        [HttpPut("milestones/{id}/complete")]
        public async Task<IActionResult> CompleteMilestone(int id)
        {
            var milestone = await _context.Milestones
                .Include(m => m.Goal)
                .FirstOrDefaultAsync(m => m.MilestoneId == id);

            if (milestone == null) return NotFound();

            milestone.IsCompleted = true;
            milestone.CompletedAt = DateTime.UtcNow;

            // Recalculate goal progress
            var allMilestones = await _context.Milestones
                .Where(m => m.GoalId == milestone.GoalId).ToListAsync();
            var completedCount = allMilestones.Count(m => m.IsCompleted);
            milestone.Goal.ProgressPercentage = allMilestones.Count > 0
                ? (int)Math.Round((double)completedCount / allMilestones.Count * 100)
                : 0;

            await _context.SaveChangesAsync();
            return Ok(milestone);
        }

        // ========================= GOAL ↔ HABIT =========================

        [HttpPost("goal-habits")]
        public async Task<IActionResult> LinkHabitToGoal([FromBody] CreateGoalHabitDto dto)
        {
            var existing = await _context.GoalHabits
                .FirstOrDefaultAsync(gh => gh.GoalId == dto.GoalId && gh.HabitId == dto.HabitId);

            if (existing != null) return Conflict(new { message = "Already linked" });

            var goalHabit = new GoalHabit
            {
                GoalId = dto.GoalId,
                HabitId = dto.HabitId,
                CreatedAt = DateTime.UtcNow
            };

            _context.GoalHabits.Add(goalHabit);
            await _context.SaveChangesAsync();
            return Ok(goalHabit);
        }

        [HttpDelete("goal-habits/{goalId}/{habitId}")]
        public async Task<IActionResult> UnlinkHabitFromGoal(int goalId, int habitId)
        {
            var link = await _context.GoalHabits
                .FirstOrDefaultAsync(gh => gh.GoalId == goalId && gh.HabitId == habitId);

            if (link == null) return NotFound();
            _context.GoalHabits.Remove(link);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Unlinked" });
        }

        // ========================= DAILY LOGS =========================

        [HttpGet("daily-logs")]
        public async Task<IActionResult> GetDailyLogs([FromQuery] int userId,
            [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var query = _context.DailyLogs.Where(d => d.UserId == userId);

            if (from.HasValue) query = query.Where(d => d.LogDate >= from.Value);
            if (to.HasValue) query = query.Where(d => d.LogDate <= to.Value);

            return Ok(await query.OrderByDescending(d => d.LogDate).ToListAsync());
        }

        [HttpGet("daily-logs/{userId}/{date}")]
        public async Task<IActionResult> GetDailyLog(int userId, DateTime date)
        {
            var log = await _context.DailyLogs
                .FirstOrDefaultAsync(d => d.UserId == userId && d.LogDate == date.Date);

            if (log == null) return NotFound();
            return Ok(log);
        }

        [HttpPost("daily-logs")]
        public async Task<IActionResult> CreateOrUpdateDailyLog([FromBody] CreateDailyLogDto dto)
        {
            var existing = await _context.DailyLogs
                .FirstOrDefaultAsync(d => d.UserId == dto.UserId && d.LogDate == dto.LogDate.Date);

            if (existing != null)
            {
                // Update existing
                existing.MorningMood = dto.MorningMood ?? existing.MorningMood;
                existing.EnergyLevel = dto.EnergyLevel ?? existing.EnergyLevel;
                existing.StressLevel = dto.StressLevel ?? existing.StressLevel;
                existing.Gratitude = dto.Gratitude ?? existing.Gratitude;
                existing.WinOfTheDay = dto.WinOfTheDay ?? existing.WinOfTheDay;
                existing.LessonLearned = dto.LessonLearned ?? existing.LessonLearned;
                existing.TomorrowIntention = dto.TomorrowIntention ?? existing.TomorrowIntention;
                existing.SleepQuality = dto.SleepQuality ?? existing.SleepQuality;
                existing.SleepHours = dto.SleepHours ?? existing.SleepHours;
                await _context.SaveChangesAsync();
                return Ok(existing);
            }

            var log = new DailyLog
            {
                UserId = dto.UserId,
                LogDate = dto.LogDate.Date,
                MorningMood = dto.MorningMood ?? string.Empty,
                EnergyLevel = dto.EnergyLevel,
                StressLevel = dto.StressLevel,
                Gratitude = dto.Gratitude ?? string.Empty,
                WinOfTheDay = dto.WinOfTheDay ?? string.Empty,
                LessonLearned = dto.LessonLearned ?? string.Empty,
                TomorrowIntention = dto.TomorrowIntention ?? string.Empty,
                SleepQuality = dto.SleepQuality,
                SleepHours = dto.SleepHours,
                CreatedAt = DateTime.UtcNow
            };

            _context.DailyLogs.Add(log);
            await _context.SaveChangesAsync();
            return Ok(log);
        }

        // ========================= USER PROGRESS =========================

        [HttpGet("user-progress/{userId}")]
        public async Task<IActionResult> GetUserProgress(int userId)
        {
            var progress = await _context.UserProgresses
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (progress == null) return NotFound();
            return Ok(progress);
        }

        [HttpPost("user-progress")]
        public async Task<IActionResult> CreateUserProgress([FromBody] CreateUserProgressDto dto)
        {
            var existing = await _context.UserProgresses
                .FirstOrDefaultAsync(p => p.UserId == dto.UserId);

            if (existing != null) return Ok(existing);

            var progress = new UserProgress
            {
                UserId = dto.UserId,
                TotalPoints = 0,
                CurrentLevel = 1,
                CurrentStreak = 0,
                LongestStreak = 0,
                TotalHabitsCompleted = 0,
                TotalGoalsCompleted = 0,
                LastUpdated = DateTime.UtcNow
            };

            _context.UserProgresses.Add(progress);
            await _context.SaveChangesAsync();
            return Ok(progress);
        }

        // ========================= ACHIEVEMENTS =========================

        [HttpGet("achievements")]
        public async Task<IActionResult> GetAchievements()
        {
            return Ok(await _context.Achievements.Where(a => a.IsActive).ToListAsync());
        }

        [HttpGet("user-achievements/{userId}")]
        public async Task<IActionResult> GetUserAchievements(int userId)
        {
            var achievements = await _context.UserAchievements
                .Where(ua => ua.UserId == userId)
                .Include(ua => ua.Achievement)
                .OrderByDescending(ua => ua.UnlockedAt)
                .ToListAsync();
            return Ok(achievements);
        }

        [HttpPost("user-achievements/{userId}/{achievementId}/viewed")]
        public async Task<IActionResult> MarkAchievementViewed(int userId, int achievementId)
        {
            var ua = await _context.UserAchievements
                .FirstOrDefaultAsync(x => x.UserId == userId && x.AchievementId == achievementId);

            if (ua == null) return NotFound();
            ua.IsViewed = true;
            await _context.SaveChangesAsync();
            return Ok(ua);
        }

        // ========================= ANALYTICS =========================

        [HttpGet("analytics/{userId}/summary")]
        public async Task<IActionResult> GetAnalyticsSummary(int userId,
            [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var fromDate = from ?? DateTime.UtcNow.AddDays(-30);
            var toDate = to ?? DateTime.UtcNow;

            var habitLogs = await _context.HabitLogs
                .Where(l => l.UserId == userId && l.LogDate >= fromDate && l.LogDate <= toDate)
                .ToListAsync();

            var habits = await _context.Habits
                .Where(h => h.UserId == userId && h.IsActive)
                .ToListAsync();

            var totalCompleted = habitLogs.Count(l => l.IsCompleted);
            var totalPossible = habitLogs.Count;
            var completionRate = totalPossible > 0
                ? Math.Round((double)totalCompleted / totalPossible * 100, 1) : 0;

            // Best day of week
            var byDayOfWeek = habitLogs
                .Where(l => l.IsCompleted)
                .GroupBy(l => l.LogDate.DayOfWeek)
                .Select(g => new { Day = g.Key.ToString(), Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            // Daily breakdown for heat map
            var dailyBreakdown = habitLogs
                .GroupBy(l => l.LogDate)
                .Select(g => new
                {
                    Date = g.Key,
                    Completed = g.Count(l => l.IsCompleted),
                    Total = g.Count(),
                    Percentage = g.Count() > 0
                        ? Math.Round((double)g.Count(l => l.IsCompleted) / g.Count() * 100, 0) : 0
                })
                .OrderBy(x => x.Date)
                .ToList();

            var progress = await _context.UserProgresses.FirstOrDefaultAsync(p => p.UserId == userId);

            return Ok(new
            {
                UserId = userId,
                Period = new { From = fromDate, To = toDate },
                TotalHabitsCompleted = totalCompleted,
                TotalPossible = totalPossible,
                CompletionRate = completionRate,
                CurrentStreak = progress?.CurrentStreak ?? 0,
                LongestStreak = progress?.LongestStreak ?? 0,
                CurrentLevel = progress?.CurrentLevel ?? 1,
                TotalPoints = progress?.TotalPoints ?? 0,
                ActiveHabitsCount = habits.Count,
                BestDayOfWeek = byDayOfWeek.FirstOrDefault()?.Day,
                DailyBreakdown = dailyBreakdown
            });
        }

        [HttpGet("analytics/{userId}/habits")]
        public async Task<IActionResult> GetHabitAnalytics(int userId,
            [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var fromDate = from ?? DateTime.UtcNow.AddDays(-30);
            var toDate = to ?? DateTime.UtcNow;

            var habits = await _context.Habits
                .Where(h => h.UserId == userId && h.IsActive)
                .Include(h => h.HabitLogs.Where(l => l.LogDate >= fromDate && l.LogDate <= toDate))
                .ToListAsync();

            var habitStats = habits.Select(h => new
            {
                h.HabitId,
                h.Name,
                h.Category,
                h.Color,
                TotalLogs = h.HabitLogs.Count,
                CompletedLogs = h.HabitLogs.Count(l => l.IsCompleted),
                CompletionRate = h.HabitLogs.Count > 0
                    ? Math.Round((double)h.HabitLogs.Count(l => l.IsCompleted) / h.HabitLogs.Count * 100, 1) : 0
            }).OrderByDescending(x => x.CompletionRate);

            return Ok(habitStats);
        }

        // ========================= MOTIVATIONAL CONTENT =========================

        [HttpGet("motivational-content")]
        public async Task<IActionResult> GetMotivationalContent(
            [FromQuery] string? category, [FromQuery] string? contentType)
        {
            var query = _context.MotivationalContents.Where(m => m.IsActive);

            if (!string.IsNullOrEmpty(category)) query = query.Where(m => m.Category == category);
            if (!string.IsNullOrEmpty(contentType)) query = query.Where(m => m.ContentType == contentType);

            var allContent = await query.ToListAsync();

            // Return a random item if no filters (daily quote)
            if (!string.IsNullOrEmpty(category) || !string.IsNullOrEmpty(contentType))
                return Ok(allContent);

            if (!allContent.Any()) return Ok(new List<MotivationalContent>());

            var random = allContent[new Random().Next(allContent.Count)];
            return Ok(random);
        }

        [HttpPost("motivational-content")]
        public async Task<IActionResult> CreateMotivationalContent([FromBody] CreateMotivationalContentDto dto)
        {
            var content = new MotivationalContent
            {
                ContentType = dto.ContentType,
                Title = dto.Title,
                Content = dto.Content,
                Category = dto.Category,
                Author = dto.Author,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.MotivationalContents.Add(content);
            await _context.SaveChangesAsync();
            return Ok(content);
        }

        // ========================= TODAY DASHBOARD =========================

        [HttpGet("dashboard/{userId}")]
        public async Task<IActionResult> GetTodayDashboard(int userId)
        {
            var today = DateTime.UtcNow.Date;

            var habits = await _context.Habits
                .Where(h => h.UserId == userId && h.IsActive)
                .OrderBy(h => h.DisplayOrder)
                .ToListAsync();

            var todayLogs = await _context.HabitLogs
                .Where(l => l.UserId == userId && l.LogDate == today)
                .ToListAsync();

            var progress = await _context.UserProgresses
                .FirstOrDefaultAsync(p => p.UserId == userId);

            var todayLog = await _context.DailyLogs
                .FirstOrDefaultAsync(d => d.UserId == userId && d.LogDate == today);

            var habitsWithStatus = habits.Select(h => new
            {
                h.HabitId,
                h.Name,
                h.Category,
                h.HabitType,
                h.Color,
                h.PreferredTime,
                IsCompletedToday = todayLogs.Any(l => l.HabitId == h.HabitId && l.IsCompleted),
                LogId = todayLogs.FirstOrDefault(l => l.HabitId == h.HabitId)?.HabitLogId
            }).ToList();

            var completedCount = habitsWithStatus.Count(h => h.IsCompletedToday);

            return Ok(new
            {
                Date = today,
                TotalHabits = habits.Count,
                CompletedHabits = completedCount,
                CompletionPercentage = habits.Count > 0
                    ? Math.Round((double)completedCount / habits.Count * 100, 0) : 0,
                CurrentStreak = progress?.CurrentStreak ?? 0,
                CurrentLevel = progress?.CurrentLevel ?? 1,
                TotalPoints = progress?.TotalPoints ?? 0,
                Habits = habitsWithStatus,
                HasDailyLog = todayLog != null,
                DailyLogId = todayLog?.DailyLogId
            });
        }

        // ========================= HELPER METHODS =========================

        private async Task UpdateUserProgressAsync(int userId)
        {
            var progress = await _context.UserProgresses
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (progress == null) return;

            // Total completed
            progress.TotalHabitsCompleted = await _context.HabitLogs
                .CountAsync(l => l.UserId == userId && l.IsCompleted);

            // Calculate streak
            var today = DateTime.UtcNow.Date;
            var streak = 0;
            var checkDate = today;

            while (true)
            {
                var logsOnDay = await _context.HabitLogs
                    .Where(l => l.UserId == userId && l.LogDate == checkDate)
                    .ToListAsync();

                if (!logsOnDay.Any() || !logsOnDay.Any(l => l.IsCompleted)) break;
                streak++;
                checkDate = checkDate.AddDays(-1);
            }

            progress.CurrentStreak = streak;
            if (streak > progress.LongestStreak) progress.LongestStreak = streak;

            // Points: 10 per completion, bonus for streaks
            var recentLogs = await _context.HabitLogs
                .CountAsync(l => l.UserId == userId && l.IsCompleted);
            progress.TotalPoints = recentLogs * 10 + (streak * 5);

            // Level: every 500 points
            progress.CurrentLevel = Math.Max(1, progress.TotalPoints / 500 + 1);
            progress.LastUpdated = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}