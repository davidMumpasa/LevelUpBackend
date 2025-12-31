using Microsoft.AspNetCore.Mvc;
using LevelUpBackend.Data;
using LevelUpBackend.Entities;
using Microsoft.EntityFrameworkCore;

namespace LevelUpBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly LifeImprovementDbContext _context;

        public TestController(LifeImprovementDbContext context)
        {
            _context = context;
        }

        // GET: api/Test/users
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        // POST: api/Test/users
        [HttpPost("users")]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            user.CreatedAt = DateTime.UtcNow;
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUsers), new { id = user.UserId }, user);
        }

        // GET: api/Test/habits
        [HttpGet("habits")]
        public async Task<IActionResult> GetHabits()
        {
            var habits = await _context.Habits.Include(h => h.User).ToListAsync();
            return Ok(habits);
        }

        // POST: api/Test/habits
        [HttpPost("habits")]
        public async Task<IActionResult> CreateHabit([FromBody] Habit habit)
        {
            habit.CreatedAt = DateTime.UtcNow;
            _context.Habits.Add(habit);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetHabits), new { id = habit.HabitId }, habit);
        }
    }
}
