namespace Smart.Converter.Converters;

using System.Globalization;

using Smart.Converter.Types;

#pragma warning disable CA2263
public sealed class DelegateConverterFactoryTests
{
    [Fact]
    public void RegisteredTypeIsConverted()
    {
        var converter = CreateConverter(new DelegateConverterFactory<int, ConstructorClassType>(static x => new ConstructorClassType(x)));
        Assert.True(converter.CanConvert(typeof(int), typeof(ConstructorClassType)));
        Assert.Equal(1, converter.Convert<ConstructorClassType>(1)!.Value);
        Assert.True(converter.TryConvert(1, typeof(ConstructorClassType), out var result));
        Assert.Equal(1, Assert.IsType<ConstructorClassType>(result).Value);
    }

    [Fact]
    public void NullableTargetIsConverted()
    {
        var converter = CreateConverter(new DelegateConverterFactory<string, TimeZoneOffset>(TimeZoneOffset.Parse));
        Assert.Equal(new TimeZoneOffset(9), converter.Convert("9", typeof(TimeZoneOffset?)));
        Assert.True(converter.TryConvert("9", typeof(TimeZoneOffset?), out var result));
        Assert.Equal(9, Assert.IsType<TimeZoneOffset>(result).Hours);
    }

    [Fact]
    public void ExceptionIsFailure()
    {
        var converter = CreateConverter(new DelegateConverterFactory<string, TimeZoneOffset>(TimeZoneOffset.Parse));
        Assert.Equal(default(TimeZoneOffset), converter.Convert("x", typeof(TimeZoneOffset)));
        Assert.Null(converter.Convert("x", typeof(TimeZoneOffset?)));
        Assert.False(converter.TryConvert("x", typeof(TimeZoneOffset), out _));
        Assert.False(converter.TryConvert("x", typeof(TimeZoneOffset?), out _));
    }

    [Fact]
    public void DerivedSourceIsConverted()
    {
        var converter = CreateConverter(new DelegateConverterFactory<IEnumerable<string>, List<int>>(static x => [.. x.Select(static y => Int32.Parse(y, CultureInfo.InvariantCulture))]));
        Assert.Equal([1, 2], converter.Convert<List<int>>(new List<string> { "1", "2" }));
        Assert.Equal([1, 2], converter.Convert<List<int>>(new Queue<string>(["1", "2"])));
    }

    [Fact]
    public void OtherTypesAreNotConverted()
    {
        var converter = CreateConverter(new DelegateConverterFactory<uint[], ConstructorClassType>(static x => new ConstructorClassType(x.Length)));
        Assert.True(converter.CanConvert(typeof(uint[]), typeof(ConstructorClassType)));
        Assert.False(converter.CanConvert(typeof(int[]), typeof(ConstructorClassType)));
        Assert.False(converter.CanConvert(typeof(uint), typeof(ConstructorClassType)));
        Assert.False(converter.CanConvert(typeof(uint[]), typeof(ArrayConstructorType)));
    }

    [Fact]
    public void RegisteredElementIsUsedInCollection()
    {
        var converter = new ObjectConverter([new DelegateConverterFactory<string, TimeZoneOffset>(TimeZoneOffset.Parse), .. DefaultObjectFactories.Create()]);
        Assert.Equal([new TimeZoneOffset(1), new TimeZoneOffset(2)], converter.Convert<TimeZoneOffset[]>(new List<string> { "1", "2" })!);
        Assert.False(converter.TryConvert(new List<string> { "1", "x" }, typeof(TimeZoneOffset[]), out _));
    }

    [Fact]
    public void WithoutReflectionFactoriesConvertSameAsDefault()
    {
        var converter = new ObjectConverter(DefaultObjectFactories.CreateWithoutReflection());
        var expected = new ObjectConverter();
        foreach (var (value, type) in new (object, Type)[]
        {
            ("1", typeof(int)), (1, typeof(long?)), ("1.5", typeof(decimal)), ("true", typeof(bool)), ("2000-01-02", typeof(DateTime)),
            (Guid.Empty.ToString(), typeof(Guid)), ("Monday", typeof(DayOfWeek)), (DayOfWeek.Monday, typeof(string)), (1, typeof(DayOfWeek)), (1, typeof(string)), (DBNull.Value, typeof(int?))
        })
        {
            Assert.Equal(expected.Convert(value, type), converter.Convert(value, type));
        }

        Assert.False(converter.CanConvert(typeof(string[]), typeof(List<int>)));
        Assert.False(converter.CanConvert(typeof(int), typeof(ConstructorClassType)));
        Assert.False(converter.CanConvert(typeof(string), typeof(ParsableStructType)));
    }

    private static ObjectConverter CreateConverter(IConverterFactory factory) =>
        new([factory, .. DefaultObjectFactories.CreateWithoutReflection()]);

    private readonly record struct TimeZoneOffset(int Hours)
    {
        public static TimeZoneOffset Parse(string value) => new(Int32.Parse(value, CultureInfo.InvariantCulture));
    }
}
#pragma warning restore CA2263
