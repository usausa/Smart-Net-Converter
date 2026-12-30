namespace Smart.Converter.Converters;

using System.Globalization;

#pragma warning disable CA2263
public sealed class ToStringConverterFactoryTests
{
    [Fact]
    public void ObjectElementToStringIsSameAsTypedElement()
    {
        var converter = new ObjectConverter();
        var dateTime = new DateTime(2000, 1, 2, 3, 4, 5, DateTimeKind.Utc).AddTicks(1);
        object?[] values = [dateTime, new DateTimeOffset(dateTime), DateOnly.FromDateTime(dateTime), TimeOnly.FromDateTime(dateTime), 1.5, "a", null];
        var expected = values.Select(converter.Convert<string>).ToArray();
        Assert.Equal(expected, Assert.IsType<string[]>(converter.Convert(values, typeof(string[]))));
        Assert.Equal(expected, Assert.IsType<List<string>>(converter.Convert(values, typeof(List<string>))));
        Assert.True(converter.TryConvert(values, typeof(string[]), out var result));
        Assert.Equal(expected, Assert.IsType<string[]>(result));
    }

    [Fact]
    public void InterfaceElementToStringIsRoundTrip()
    {
        var converter = new ObjectConverter();
        var dateTime = new DateTime(2000, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        IFormattable[] values = [dateTime, 1.5];
        Assert.Equal([dateTime.ToString("O", CultureInfo.InvariantCulture), "1.5"], Assert.IsType<string[]>(converter.Convert(values, typeof(string[]))));
    }
}
#pragma warning restore CA2263
