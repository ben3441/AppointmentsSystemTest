namespace SixBee.App.Utilities;

public static class ClinicTime
{
    private static readonly Lazy<TimeZoneInfo> ClinicTimeZone = new(ResolveClinicTimeZone);

    public static DateTime NowLocal => TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, ClinicTimeZone.Value).DateTime;

    public static DateTime ToLocalDateTime(DateTimeOffset dateTime)
    {
        return TimeZoneInfo.ConvertTime(dateTime, ClinicTimeZone.Value).DateTime;
    }

    public static DateTimeOffset ToUtcDateTimeOffset(DateTime localDateTime)
    {
        var unspecifiedLocalDateTime = DateTime.SpecifyKind(localDateTime, DateTimeKind.Unspecified);
        var offset = ClinicTimeZone.Value.GetUtcOffset(unspecifiedLocalDateTime);
        return new DateTimeOffset(unspecifiedLocalDateTime, offset).ToUniversalTime();
    }

    private static TimeZoneInfo ResolveClinicTimeZone()
    {
        foreach (var id in new[] { "Europe/London", "GMT Standard Time" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        throw new InvalidOperationException("Unable to resolve the West Yorkshire clinic time zone.");
    }
}
