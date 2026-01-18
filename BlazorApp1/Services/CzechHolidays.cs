using System.Globalization;

namespace BlazorApp1.Services;

public static class CzechHolidays
{
    // FIXED holidays (day + month)
    private static readonly (int Day, int Month)[] FixedHolidays =
    {
        (1, 1),   // Nový rok
        (1, 5),   // Svátek práce
        (8, 5),   // Den vítězství
        (5, 7),   // Cyril a Metoděj
        (6, 7),   // Jan Hus
        (28, 9),  // Den české státnosti
        (28, 10), // Vznik ČSR
        (17, 11), // Den boje za svobodu
        (24, 12), // Štědrý den
        (25, 12), // Vánoce
        (26, 12)  // Vánoce
    };

    public static bool IsHoliday(DateTime date)
    {
        return FixedHolidays.Any(h =>
            h.Day == date.Day &&
            h.Month == date.Month
        );
    }
}
