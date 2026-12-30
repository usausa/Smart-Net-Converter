namespace Smart.Converter.Converters;

using System.Globalization;

#pragma warning disable CA2263
public sealed class DateTimeConverterFactoryRoundTripTests
{
    private static readonly long[] Ticks =
    [
        new DateTime(2000, 1, 2, 3, 4, 5).AddTicks(1234567).Ticks,
        new DateTime(2000, 1, 2, 3, 4, 5).Ticks,
        new DateTime(2000, 1, 2).AddTicks(1).Ticks
    ];

    //--------------------------------------------------------------------------------
    // Round trip
    //--------------------------------------------------------------------------------

    [Theory]
    [InlineData(DateTimeKind.Unspecified)]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    public void DateTimeThroughStringKeepsTicksAndKind(DateTimeKind kind)
    {
        var converter = new ObjectConverter();
        foreach (var ticks in Ticks)
        {
            var value = new DateTime(ticks, kind);
            var text = Assert.IsType<string>(converter.Convert(value, typeof(string)));
            Assert.Equal(value.ToString("O", CultureInfo.InvariantCulture), text);

            AssertDateTime(value, converter.Convert(text, typeof(DateTime)));
            AssertDateTime(value, converter.Convert(text, typeof(DateTime?)));
            Assert.True(converter.TryConvert(text, typeof(DateTime), out var result));
            AssertDateTime(value, result);
            Assert.True(converter.TryConvert(text, typeof(DateTime?), out result));
            AssertDateTime(value, result);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    [InlineData(-5)]
    public void DateTimeOffsetThroughStringKeepsTicksAndOffset(int hours)
    {
        var converter = new ObjectConverter();
        foreach (var ticks in Ticks)
        {
            var value = new DateTimeOffset(ticks, TimeSpan.FromHours(hours));
            var text = Assert.IsType<string>(converter.Convert(value, typeof(string)));
            Assert.True(value.EqualsExact(Assert.IsType<DateTimeOffset>(converter.Convert(text, typeof(DateTimeOffset)))));
            Assert.True(converter.TryConvert(text, typeof(DateTimeOffset?), out var result));
            Assert.True(value.EqualsExact(Assert.IsType<DateTimeOffset>(result)));
        }
    }

    [Theory]
    [InlineData(DateTimeKind.Unspecified)]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    public void DateTimeThroughDateTimeOffset(DateTimeKind kind)
    {
        var converter = new ObjectConverter();
        foreach (var ticks in Ticks)
        {
            var value = new DateTime(ticks, kind);
            var offset = Assert.IsType<DateTimeOffset>(converter.Convert(value, typeof(DateTimeOffset)));
            var expectedKind = offset.Offset == TimeSpan.Zero ? DateTimeKind.Utc : DateTimeKind.Local;
            AssertDateTime(new DateTime(ticks, expectedKind), converter.Convert(offset, typeof(DateTime)));
        }
    }

    //--------------------------------------------------------------------------------
    // DateTimeOffset to DateTime
    //--------------------------------------------------------------------------------

    [Fact]
    public void UtcDateTimeOffsetToDateTimeIsUtc()
    {
        foreach (var ticks in (long[])[..Ticks, DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks])
        {
            AssertDateTimeOffsetToDateTime(new DateTimeOffset(ticks, TimeSpan.Zero), DateTimeKind.Utc);
        }
    }

    [Fact]
    public void LocalDateTimeOffsetToDateTimeIsLocal()
    {
        foreach (var ticks in Ticks)
        {
            var value = new DateTimeOffset(new DateTime(ticks, DateTimeKind.Local));
            AssertDateTimeOffsetToDateTime(value, value.Offset == TimeSpan.Zero ? DateTimeKind.Utc : DateTimeKind.Local);
        }
    }

    [Fact]
    public void OtherDateTimeOffsetToDateTimeIsUnspecified()
    {
        foreach (var ticks in Ticks)
        {
            var offset = TimeZoneInfo.Local.GetUtcOffset(new DateTime(ticks)) + TimeSpan.FromMinutes(1);
            AssertDateTimeOffsetToDateTime(new DateTimeOffset(ticks, offset), DateTimeKind.Unspecified);
        }
    }

    //--------------------------------------------------------------------------------
    // Parse
    //--------------------------------------------------------------------------------

    [Theory]
    [InlineData("2000-01-02T03:04:05Z", DateTimeKind.Utc)]
    [InlineData("2000-01-02 03:04:05Z", DateTimeKind.Utc)]
    [InlineData("Sun, 02 Jan 2000 03:04:05 GMT", DateTimeKind.Utc)]
    [InlineData("2000-01-02T03:04:05", DateTimeKind.Unspecified)]
    [InlineData("2000-01-02 03:04:05", DateTimeKind.Unspecified)]
    [InlineData("01/02/2000 03:04:05", DateTimeKind.Unspecified)]
    public void StringToDateTimeKind(string value, DateTimeKind kind)
    {
        var converter = new ObjectConverter();
        AssertDateTime(new DateTime(2000, 1, 2, 3, 4, 5, kind), converter.Convert(value, typeof(DateTime)));
    }

    [Fact]
    public void StringWithOffsetToDateTimeIsLocal()
    {
        var converter = new ObjectConverter();
        var expected = new DateTimeOffset(2000, 1, 2, 3, 4, 5, TimeSpan.FromHours(-5)).LocalDateTime;
        AssertDateTime(expected, converter.Convert("2000-01-02T03:04:05-05:00", typeof(DateTime)));
    }

    //--------------------------------------------------------------------------------
    // Helper
    //--------------------------------------------------------------------------------

    private static void AssertDateTimeOffsetToDateTime(DateTimeOffset value, DateTimeKind kind)
    {
        var converter = new ObjectConverter();
        var expected = new DateTime(value.Ticks, kind);
        AssertDateTime(expected, converter.Convert(value, typeof(DateTime)));
        AssertDateTime(expected, converter.Convert(value, typeof(DateTime?)));
        Assert.True(converter.TryConvert(value, typeof(DateTime), out var result));
        AssertDateTime(expected, result);
        Assert.True(converter.TryConvert(value, typeof(DateTime?), out result));
        AssertDateTime(expected, result);
    }

    private static void AssertDateTime(DateTime expected, object? actual)
    {
        var value = Assert.IsType<DateTime>(actual);
        Assert.Equal(expected.Ticks, value.Ticks);
        Assert.Equal(expected.Kind, value.Kind);
    }
}
#pragma warning restore CA2263
