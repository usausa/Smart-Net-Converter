namespace Smart.Converter.Converters;

#pragma warning disable CA2263
public sealed class DateTimeConverterFactoryRangeTests
{
    //--------------------------------------------------------------------------------
    // Numeric to DateTime (range boundary)
    //--------------------------------------------------------------------------------

    [Fact]
    public void LongToDateTimeBoundary()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(DateTime.MinValue, converter.Convert(0L, typeof(DateTime)));
        Assert.Equal(DateTime.MaxValue, converter.Convert(DateTime.MaxValue.Ticks, typeof(DateTime)));
        Assert.Equal(default(DateTime), converter.Convert(DateTime.MaxValue.Ticks + 1, typeof(DateTime)));
        Assert.Equal(default(DateTime), converter.Convert(long.MaxValue, typeof(DateTime)));
        Assert.Equal(default(DateTime), converter.Convert(long.MinValue, typeof(DateTime)));
        Assert.Equal(default(DateTime), converter.Convert(-1L, typeof(DateTime)));
        Assert.True(converter.UsedOnly<DateTimeConverterFactory>());
    }

    [Fact]
    public void LongToNullableDateTimeBoundary()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(DateTime.MaxValue, converter.Convert(DateTime.MaxValue.Ticks, typeof(DateTime?)));
        Assert.Null(converter.Convert(DateTime.MaxValue.Ticks + 1, typeof(DateTime?)));
        Assert.Null(converter.Convert(long.MaxValue, typeof(DateTime?)));
        Assert.Null(converter.Convert(long.MinValue, typeof(DateTime?)));
        Assert.True(converter.UsedOnly<DateTimeConverterFactory>());
    }

    //--------------------------------------------------------------------------------
    // DateTime/Numeric to DateTimeOffset (range boundary)
    //--------------------------------------------------------------------------------

    [Fact]
    public void LongToDateTimeOffsetBoundary()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(new DateTimeOffset(new DateTime(2000, 1, 1)), converter.Convert(new DateTime(2000, 1, 1).Ticks, typeof(DateTimeOffset)));
        Assert.Equal(default(DateTimeOffset), converter.Convert(DateTime.MaxValue.Ticks + 1, typeof(DateTimeOffset)));
        Assert.Equal(default(DateTimeOffset), converter.Convert(long.MaxValue, typeof(DateTimeOffset)));
        Assert.Equal(default(DateTimeOffset), converter.Convert(long.MinValue, typeof(DateTimeOffset)));
        Assert.Equal(default(DateTimeOffset), converter.Convert(-1L, typeof(DateTimeOffset)));
        Assert.True(converter.UsedOnly<DateTimeConverterFactory>());
    }

    [Fact]
    public void LongToNullableDateTimeOffsetBoundary()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(new DateTimeOffset(new DateTime(2000, 1, 1)), converter.Convert(new DateTime(2000, 1, 1).Ticks, typeof(DateTimeOffset?)));
        Assert.Null(converter.Convert(DateTime.MaxValue.Ticks + 1, typeof(DateTimeOffset?)));
        Assert.Null(converter.Convert(long.MaxValue, typeof(DateTimeOffset?)));
        Assert.Null(converter.Convert(long.MinValue, typeof(DateTimeOffset?)));
        Assert.True(converter.UsedOnly<DateTimeConverterFactory>());
    }

    [Fact]
    public void DateTimeToDateTimeOffsetAroundLocalOffsetBoundary()
    {
        var converter = new TestObjectConverter();
        foreach (var value in LocalOffsetBoundaryValues())
        {
            Assert.Equal(CreateOrDefault(value), converter.Convert(value, typeof(DateTimeOffset)));
            Assert.Equal(CreateOrNull(value), converter.Convert(value, typeof(DateTimeOffset?)));
        }

        Assert.True(converter.UsedOnly<DateTimeConverterFactory>());
    }

    [Fact]
    public void LongToDateTimeOffsetAroundLocalOffsetBoundary()
    {
        var converter = new TestObjectConverter();
        foreach (var value in LocalOffsetBoundaryValues().Where(static x => x.Kind == DateTimeKind.Unspecified))
        {
            Assert.Equal(CreateOrDefault(value), converter.Convert(value.Ticks, typeof(DateTimeOffset)));
            Assert.Equal(CreateOrNull(value), converter.Convert(value.Ticks, typeof(DateTimeOffset?)));
        }

        Assert.True(converter.UsedOnly<DateTimeConverterFactory>());
    }

    //--------------------------------------------------------------------------------
    // Numeric to TimeSpan (every long is accepted; new TimeSpan(long) never throws)
    //--------------------------------------------------------------------------------

    [Fact]
    public void LongToTimeSpanAcceptsAllValues()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(new TimeSpan(-1L), converter.Convert(-1L, typeof(TimeSpan)));
        Assert.Equal(TimeSpan.MaxValue, converter.Convert(long.MaxValue, typeof(TimeSpan)));
        Assert.Equal(TimeSpan.MinValue, converter.Convert(long.MinValue, typeof(TimeSpan)));
        Assert.True(converter.UsedOnly<DateTimeConverterFactory>());
    }

    [Fact]
    public void LongToNullableTimeSpanAcceptsAllValues()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(new TimeSpan(-1L), converter.Convert(-1L, typeof(TimeSpan?)));
        Assert.Equal(TimeSpan.MaxValue, converter.Convert(long.MaxValue, typeof(TimeSpan?)));
        Assert.Equal(TimeSpan.MinValue, converter.Convert(long.MinValue, typeof(TimeSpan?)));
        Assert.True(converter.UsedOnly<DateTimeConverterFactory>());
    }

    //--------------------------------------------------------------------------------
    // Other numeric (range boundary)
    //--------------------------------------------------------------------------------

    [Fact]
    public void NumericOutOfTickRangeFails()
    {
        var maxTicks = DateTime.MaxValue.Ticks;
        object[] outOfDateTime = [maxTicks + 1m, -1m, Decimal.MaxValue, Decimal.MinValue, (ulong)maxTicks + 1, UInt64.MaxValue, 1e30, -1e30, Double.NaN, Double.PositiveInfinity, 1e30f, Single.NaN, -1, -1L];
        object[] outOfTimeSpan = [Int64.MaxValue + 1m, Int64.MinValue - 1m, Decimal.MaxValue, Decimal.MinValue, Int64.MaxValue + 1UL, UInt64.MaxValue, 1e30, -1e30, Double.NaN, Double.PositiveInfinity, 1e30f, Single.NaN];
        foreach (var value in outOfDateTime)
        {
            AssertOutOfRange(value, typeof(DateTime), typeof(DateTime?), default(DateTime));
            AssertOutOfRange(value, typeof(DateTimeOffset), typeof(DateTimeOffset?), default(DateTimeOffset));
        }

        foreach (var value in outOfTimeSpan)
        {
            AssertOutOfRange(value, typeof(TimeSpan), typeof(TimeSpan?), default(TimeSpan));
        }
    }

    [Fact]
    public void NumericInTickRangeSucceeds()
    {
        var ticks = new DateTime(2000, 1, 1).Ticks;
        foreach (var value in (object[])[ticks, (ulong)ticks, (decimal)ticks, ticks + 0.5m, (double)ticks])
        {
            AssertInRange(value, typeof(DateTime), typeof(DateTime?), new DateTime(ticks));
            AssertInRange(value, typeof(DateTimeOffset), typeof(DateTimeOffset?), new DateTimeOffset(new DateTime(ticks)));
            AssertInRange(value, typeof(TimeSpan), typeof(TimeSpan?), new TimeSpan(ticks));
        }

        foreach (var value in (object[])[(byte)1, (sbyte)1, (short)1, (ushort)1, 1, 1U, 1L, 1UL, (char)1, 1.9d, 1.9f, 1.9m])
        {
            AssertInRange(value, typeof(DateTime), typeof(DateTime?), new DateTime(1));
            AssertInRange(value, typeof(TimeSpan), typeof(TimeSpan?), new TimeSpan(1));
        }

        AssertInRange((decimal)DateTime.MaxValue.Ticks, typeof(DateTime), typeof(DateTime?), DateTime.MaxValue);
        AssertInRange((decimal)Int64.MaxValue, typeof(TimeSpan), typeof(TimeSpan?), TimeSpan.MaxValue);
        AssertInRange((decimal)Int64.MinValue, typeof(TimeSpan), typeof(TimeSpan?), TimeSpan.MinValue);
        AssertInRange(-0.5m, typeof(DateTime), typeof(DateTime?), DateTime.MinValue);
    }

    [Fact]
    public void TicksToNumericOutOfRangeFails()
    {
        foreach (var value in (object[])[new DateTime(2000, 1, 1), new DateTimeOffset(new DateTime(2000, 1, 1)), new TimeSpan(1, 0, 0)])
        {
            AssertOutOfRange(value, typeof(byte), typeof(byte?), default(byte));
            AssertOutOfRange(value, typeof(sbyte), typeof(sbyte?), default(sbyte));
            AssertOutOfRange(value, typeof(short), typeof(short?), default(short));
            AssertOutOfRange(value, typeof(ushort), typeof(ushort?), default(ushort));
            AssertOutOfRange(value, typeof(int), typeof(int?), default(int));
            AssertOutOfRange(value, typeof(uint), typeof(uint?), default(uint));
            AssertOutOfRange(value, typeof(char), typeof(char?), default(char));
        }

        AssertOutOfRange(new TimeSpan(-1), typeof(ulong), typeof(ulong?), default(ulong));
    }

    [Fact]
    public void TicksToNumericInRangeSucceeds()
    {
        foreach (var value in (object[])[new DateTime(1), new DateTimeOffset(1, TimeSpan.Zero), new TimeSpan(1)])
        {
            AssertInRange(value, typeof(byte), typeof(byte?), (byte)1);
            AssertInRange(value, typeof(int), typeof(int?), 1);
            AssertInRange(value, typeof(long), typeof(long?), 1L);
            AssertInRange(value, typeof(ulong), typeof(ulong?), 1UL);
            AssertInRange(value, typeof(double), typeof(double?), 1d);
            AssertInRange(value, typeof(decimal), typeof(decimal?), 1m);
        }
    }

    [Fact]
    public void DateTimeToDateTimeOffsetTryConvertAroundLocalOffsetBoundary()
    {
        var converter = new ObjectConverter();
        foreach (var value in LocalOffsetBoundaryValues())
        {
            var expected = CreateOrNull(value);
            Assert.Equal(expected.HasValue, converter.TryConvert(value, typeof(DateTimeOffset), out var result));
            Assert.Equal(expected, result);
            Assert.Equal(expected.HasValue, converter.TryConvert(value, typeof(DateTimeOffset?), out result));
            Assert.Equal(expected, result);
        }
    }

    private static void AssertOutOfRange(object value, Type type, Type nullableType, object defaultValue)
    {
        var converter = new ObjectConverter();
        Assert.Equal(defaultValue, converter.Convert(value, type));
        Assert.Null(converter.Convert(value, nullableType));
        Assert.False(converter.TryConvert(value, type, out var result));
        Assert.Null(result);
        Assert.False(converter.TryConvert(value, nullableType, out result));
        Assert.Null(result);
    }

    private static void AssertInRange(object value, Type type, Type nullableType, object expected)
    {
        var converter = new ObjectConverter();
        Assert.Equal(expected, converter.Convert(value, type));
        Assert.Equal(expected, converter.Convert(value, nullableType));
        Assert.True(converter.TryConvert(value, type, out var result));
        Assert.Equal(expected, result);
        Assert.True(converter.TryConvert(value, nullableType, out result));
        Assert.Equal(expected, result);
    }

    private static IEnumerable<DateTime> LocalOffsetBoundaryValues()
    {
        const long margin = TimeSpan.TicksPerHour * 14;
        var max = DateTime.MaxValue.Ticks;
        var low = TimeZoneInfo.Local.GetUtcOffset(DateTime.MinValue).Ticks;
        var high = max + TimeZoneInfo.Local.GetUtcOffset(DateTime.MaxValue).Ticks;
        long[] candidates = [0, 1, low - 1, low, low + 1, margin - 1, margin, max - margin, max - margin + 1, high - 1, high, high + 1, max - 1, max];
        foreach (var kind in (DateTimeKind[])[DateTimeKind.Unspecified, DateTimeKind.Local, DateTimeKind.Utc])
        {
            foreach (var ticks in candidates.Where(x => (x >= 0) && (x <= max)))
            {
                yield return new DateTime(ticks, kind);
            }
        }
    }

    private static DateTimeOffset CreateOrDefault(DateTime value) => CreateOrNull(value) ?? default;

    private static DateTimeOffset? CreateOrNull(DateTime value)
    {
        try
        {
            return new DateTimeOffset(value);
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
    }
}
#pragma warning restore CA2263
