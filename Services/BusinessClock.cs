namespace StockFlow.Services;
// Sri Lanka business dates (UTC+05:30, no daylight saving).
public static class BusinessClock {
    private static readonly TimeSpan Offset = TimeSpan.FromMinutes(330);
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.Add(Offset));
    public static DateTime UtcStart(DateOnly date) => date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc).Subtract(Offset);
    public static string Display(DateTime utc) => utc.Add(Offset).ToString("dd MMM yyyy, hh:mm tt");
}
