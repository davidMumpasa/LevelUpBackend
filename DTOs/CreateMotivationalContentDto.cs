using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LevelUpBackend.DTOs
{
    public class CreateMotivationalContentDto
    {
        public string ContentType { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? Author { get; set; }
    }
}