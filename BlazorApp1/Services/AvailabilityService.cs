using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class AvailabilityService
{
    private readonly ApplicationDbContext _db;

    public AvailabilityService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<TimeSlotAvailability>> GetAvailableSlots(
        string ownerUserId,
        DateTime day,
        int durationMinutes)
    {
        var result = new List<TimeSlotAvailability>();

        // ❌ сегодня и прошлое
        if (day.Date <= DateTime.Today)
            return result;

        // ❌ > 2 měsíce dopředu
        if (day.Date > DateTime.Today.AddMonths(2))
            return result;

        // ❌ víkendy
        if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            return result;

        // ❌ státní svátky ČR (základní – pevná data)
        if (IsCzechHoliday(day))
            return result;

        var dayStart = day.Date.AddHours(9);
        var dayEnd = day.Date.AddHours(16);

        var appointments = await _db.Appointments
            .Where(a =>
                a.OwnerUserId == ownerUserId &&
                !a.IsCancelled &&
                a.Start.Date == day.Date)
            .ToListAsync();

        // ❌ max 3 schůzky za den
        if (appointments.Count >= 3)
            return result;

        var slotStart = dayStart;

        while (slotStart.AddMinutes(durationMinutes) <= dayEnd)
        {
            var slotEnd = slotStart.AddMinutes(durationMinutes);

            var overlaps = appointments.Any(a =>
                slotStart < a.End.AddMinutes(15) &&
                slotEnd > a.Start.AddMinutes(-15));

            result.Add(new TimeSlotAvailability
            {
                Start = slotStart,
                End = slotEnd,
                Disabled = overlaps
            });

            slotStart = slotStart.AddMinutes(15);
        }

        return result;
    }

    private bool IsCzechHoliday(DateTime date)
    {
        // pevné svátky ČR (bonus: pohyblivé lze doplnit)
        var fixedHolidays = new (int Month, int Day)[]
        {
            (1,1),    // Nový rok
            (5,1),    // Svátek práce
            (5,8),    // Den vítězství
            (7,5),    // Cyril a Metoděj
            (7,6),    // Jan Hus
            (9,28),   // Den české státnosti
            (10,28),  // Vznik ČSR
            (11,17),  // Sametová revoluce
            (12,24), (12,25), (12,26)
        };

        return fixedHolidays.Any(h => h.Month == date.Month && h.Day == date.Day);
    }
}

public class TimeSlotAvailability
{
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public bool Disabled { get; set; }

    public string Label => $"{Start:HH:mm}-{End:HH:mm}";
}
