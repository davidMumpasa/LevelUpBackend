using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{
    public class CreateDailyLogDto
    {
        public int UserId { get; set; }
        public DateTime LogDate { get; set; }
        public string? MorningMood { get; set; } 
        public int? EnergyLevel { get; set; }      
        public int? StressLevel { get; set; }   
        public string? Gratitude { get; set; }
        public string? WinOfTheDay { get; set; }
        public string? LessonLearned { get; set; }
        public string? TomorrowIntention { get; set; }
        public int? SleepQuality { get; set; } 
        public decimal? SleepHours { get; set; }
    }
}