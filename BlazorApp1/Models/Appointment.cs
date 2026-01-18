using System;

namespace BlazorApp1.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        // owner of calendar
        public string OwnerUserId { get; set; } = string.Empty;

        public string VisitorFirstName { get; set; } = string.Empty;
        public string VisitorLastName { get; set; } = string.Empty;


        // čas schůzky
        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsCancelled { get; set; }

    }
}
