namespace Smart.Converter.Converters;

#pragma warning disable CA2263
public sealed class DateTimeConverterFactoryDateOnlyTests
{
    private static readonly DateOnly Date = new(2000, 1, 2);

    private static readonly TimeOnly Time = new TimeOnly(3, 4, 5).Add(TimeSpan.FromTicks(1234567));

    //--------------------------------------------------------------------------------
    // DateTime
    //--------------------------------------------------------------------------------

    [Theory]
    [InlineData(DateTimeKind.Unspecified)]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    public void DateTimeToDateOnlyAndTimeOnly(DateTimeKind kind)
    {
        AssertDateAndTime(Date.ToDateTime(Time, kind));
    }

    [Theory]
    [InlineData(-12)]
    [InlineData(0)]
    [InlineData(14)]
    public void DateTimeOffsetToDateOnlyAndTimeOnly(int hours)
    {
        AssertDateAndTime(new DateTimeOffset(Date.ToDateTime(Time), TimeSpan.FromHours(hours)));
    }

    //--------------------------------------------------------------------------------
    // String
    //--------------------------------------------------------------------------------

    [Theory]
    [InlineData("2000-01-02 03:04:05.1234567")]
    [InlineData("2000-01-02T03:04:05.1234567")]
    [InlineData("2000-01-02T03:04:05.1234567Z")]
    public void DateTimeStringToDateOnlyAndTimeOnly(string value)
    {
        AssertDateAndTime(value);
    }

    [Theory]
    [InlineData("2000-01-02T00:00:00Z")]
    [InlineData("2000-01-02T12:00:00Z")]
    [InlineData("2000-01-02T23:59:59Z")]
    public void UtcDateTimeStringToDateOnlyIsNotLocal(string value)
    {
        var converter = new ObjectConverter();
        Assert.Equal(Date, converter.Convert(value, typeof(DateOnly)));
        Assert.True(converter.TryConvert(value, typeof(DateOnly), out var result));
        Assert.Equal(Date, result);
    }

    [Fact]
    public void DateTimeStringWithOffsetToDateOnlyAndTimeOnlyIsLocal()
    {
        var converter = new ObjectConverter();
        foreach (var hours in (int[])[-12, 14])
        {
            var value = new DateTimeOffset(Date.ToDateTime(Time), TimeSpan.FromHours(hours));
            var text = Assert.IsType<string>(converter.Convert(value, typeof(string)));
            Assert.Equal(DateOnly.FromDateTime(value.LocalDateTime), converter.Convert(text, typeof(DateOnly)));
            Assert.Equal(TimeOnly.FromDateTime(value.LocalDateTime), converter.Convert(text, typeof(TimeOnly)));
        }
    }

    [Fact]
    public void DateOnlyThroughStringKeepsValue()
    {
        var converter = new TestObjectConverter();
        foreach (var value in (DateOnly[])[DateOnly.MinValue, Date, DateOnly.MaxValue])
        {
            var text = Assert.IsType<string>(converter.Convert(value, typeof(string)));
            Assert.Equal(value.ToString("O", null), text);
            Assert.Equal(value, converter.Convert(text, typeof(DateOnly)));
            Assert.Equal(value, converter.Convert(text, typeof(DateOnly?)));
        }

        Assert.True(converter.UsedIn(typeof(DateTimeConverterFactory), typeof(ToStringConverterFactory)));
    }

    [Fact]
    public void TimeOnlyThroughStringKeepsValue()
    {
        var converter = new TestObjectConverter();
        foreach (var value in (TimeOnly[])[TimeOnly.MinValue, Time, TimeOnly.MaxValue])
        {
            var text = Assert.IsType<string>(converter.Convert(value, typeof(string)));
            Assert.Equal(value.ToString("O", null), text);
            Assert.Equal(value, converter.Convert(text, typeof(TimeOnly)));
            Assert.Equal(value, converter.Convert(text, typeof(TimeOnly?)));
        }

        Assert.True(converter.UsedIn(typeof(DateTimeConverterFactory), typeof(ToStringConverterFactory)));
    }

    [Theory]
    [InlineData("0001-01-01 00:00:00")]
    [InlineData("01/01/0001 12:34:56")]
    [InlineData("0001-01-01T00:00:00.0000000Z")]
    public void MinDateTimeStringToDateOnly(string value)
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert(value, typeof(DateOnly), out var result));
        Assert.Equal(DateOnly.MinValue, result);
        Assert.Equal(DateOnly.MinValue, converter.Convert(value, typeof(DateOnly?)));
    }

    [Fact]
    public void DateStringToTimeOnlyIsMidnight()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert("2000-01-02", typeof(TimeOnly), out var result));
        Assert.Equal(TimeOnly.MinValue, result);
    }

    [Theory]
    [InlineData("x", typeof(DateOnly))]
    [InlineData("12:34", typeof(DateOnly))]
    [InlineData("12:34:56.7", typeof(DateOnly))]
    [InlineData("12:34Z", typeof(DateOnly))]
    [InlineData("24:00", typeof(DateOnly))]
    [InlineData("24:00:00", typeof(DateOnly))]
    [InlineData("2000-13-01", typeof(DateOnly))]
    [InlineData("x", typeof(TimeOnly))]
    [InlineData("25:00", typeof(TimeOnly))]
    [InlineData("2000-01-02 25:00", typeof(TimeOnly))]
    public void InvalidStringToDateOnlyAndTimeOnlyFails(string value, Type targetType)
    {
        var converter = new ObjectConverter();
        var nullableType = typeof(Nullable<>).MakeGenericType(targetType);
        Assert.Equal(Activator.CreateInstance(targetType), converter.Convert(value, targetType));
        Assert.Null(converter.Convert(value, nullableType));
        Assert.False(converter.TryConvert(value, targetType, out _));
        Assert.False(converter.TryConvert(value, nullableType, out _));
    }

    //--------------------------------------------------------------------------------
    // Helper
    //--------------------------------------------------------------------------------

    private static void AssertDateAndTime(object value)
    {
        var converter = new TestObjectConverter();
        Assert.Equal(Date, converter.Convert(value, typeof(DateOnly)));
        Assert.Equal(Date, converter.Convert(value, typeof(DateOnly?)));
        Assert.Equal(Time, converter.Convert(value, typeof(TimeOnly)));
        Assert.Equal(Time, converter.Convert(value, typeof(TimeOnly?)));
        Assert.True(converter.UsedOnly<DateTimeConverterFactory>());

        var objectConverter = new ObjectConverter();
        Assert.True(objectConverter.TryConvert(value, typeof(DateOnly), out var result));
        Assert.Equal(Date, result);
        Assert.True(objectConverter.TryConvert(value, typeof(TimeOnly?), out result));
        Assert.Equal(Time, result);
    }
}
#pragma warning restore CA2263
