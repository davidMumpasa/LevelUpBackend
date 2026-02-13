using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{
    public class UpdateUserDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? TimeZone { get; set; }
        public string? MotivationStyle { get; set; }
        public bool? IsMorningPerson { get; set; }
    }
}