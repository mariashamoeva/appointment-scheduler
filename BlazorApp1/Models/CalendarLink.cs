using System;
namespace BlazorApp1.Models
{
    public class CalendarLink
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;

        public bool IsUsed { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
