namespace HospitalApi.Services;

/// the clinic's clock: time zone, opening hours,working days and slot length. Every service using this is better than
/// repeating TimeSpan.FromHours(3), 8:00, 16:00 etc.

public static class ClinicTime
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(3);

    public static readonly TimeSpan OpeningTime = TimeSpan.FromHours(8);
    public static readonly TimeSpan ClosingTime = TimeSpan.FromHours(16);

    public const int SlotMinutes = 30;
    public static readonly TimeSpan SlotLength = TimeSpan.FromMinutes(SlotMinutes);

    public static DateOnly Today =>
        DateOnly.FromDateTime(DateTimeOffset.UtcNow.ToOffset(Offset).DateTime);

    public static DateTimeOffset ToClinic(DateTimeOffset value) => value.ToOffset(Offset);

    public static bool IsWorkingDay(DayOfWeek day) =>
        day != DayOfWeek.Friday && day != DayOfWeek.Saturday;

    public static bool IsWorkingDay(DateOnly date) => IsWorkingDay(date.DayOfWeek);

    public static (DateTimeOffset Start, DateTimeOffset End) DayRange(DateOnly date)
    {
        var start = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), Offset);
        return (start, start.AddDays(1));
    }

    /// 08:00, 08:30 - 15:30
    public static IEnumerable<TimeSpan> SlotTimes()
    {
        for (var t = OpeningTime; t < ClosingTime; t += SlotLength)
            yield return t;
    }
}