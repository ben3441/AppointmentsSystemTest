using SixBee.App.Utilities;

namespace SixBee.App.Tests.Utilities;

public class ClinicTimeTests
{
    [Fact]
    public void ToUtcDateTimeOffset_ConvertsSummerUkLocalTimeToUtc()
    {
        var result = ClinicTime.ToUtcDateTimeOffset(new DateTime(2030, 6, 15, 10, 0, 0));

        Assert.Equal(new DateTimeOffset(2030, 6, 15, 9, 0, 0, TimeSpan.Zero), result);
    }

    [Fact]
    public void ToLocalDateTime_RoundTripsStoredUtcValueBackToUkLocalTime()
    {
        var storedUtc = new DateTimeOffset(2030, 12, 15, 10, 0, 0, TimeSpan.Zero);

        var result = ClinicTime.ToLocalDateTime(storedUtc);

        Assert.Equal(new DateTime(2030, 12, 15, 10, 0, 0), result);
    }
}
