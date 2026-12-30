namespace Smart.Converter.Converters;

using System.Globalization;
using System.Net;
using System.Numerics;

using Smart.Converter.Types;

#pragma warning disable CA2263
public sealed class ParsableConverterFactoryTests
{
    public static TheoryData<string, object> ValueTypes => new()
    {
        { "1.5", (Half)1.5 },
        { "170141183460469231731687303715884105727", Int128.MaxValue },
        { "340282366920938463463374607431768211455", UInt128.MaxValue },
        { "<1; 2>", new Complex(1, 2) },
        { "10.0.0.0/8", new IPNetwork(IPAddress.Parse("10.0.0.0"), 8) },
        { "12", new ParsableStructType(12) }
    };

    [Theory]
    [MemberData(nameof(ValueTypes))]
    public void StringToParsableValueType(string value, object expected)
    {
        var converter = new TestObjectConverter();
        var type = expected.GetType();
        Assert.Equal(expected, converter.Convert(value, type));
        Assert.Equal(expected, converter.Convert(value, typeof(Nullable<>).MakeGenericType(type)));
        Assert.True(converter.UsedOnly<ParsableConverterFactory>());
    }

    [Theory]
    [MemberData(nameof(ValueTypes))]
    public void InvalidStringToParsableValueType(string value, object expected)
    {
        var converter = new ObjectConverter();
        var type = expected.GetType();
        var nullableType = typeof(Nullable<>).MakeGenericType(type);
        Assert.Equal(Activator.CreateInstance(type), converter.Convert("x" + value, type));
        Assert.Null(converter.Convert("x" + value, nullableType));
        Assert.False(converter.TryConvert("x" + value, type, out _));
        Assert.False(converter.TryConvert("x" + value, nullableType, out _));
        Assert.True(converter.TryConvert(value, type, out var result));
        Assert.Equal(expected, result);
    }

    [Fact]
    public void StringToParsableStruct()
    {
        var converter = new ObjectConverter();
        Assert.Equal(12, Assert.IsType<ParsableStructType>(converter.Convert("12", typeof(ParsableStructType))).Value);
        Assert.Equal(-12, Assert.IsType<ParsableStructType>(converter.Convert("-12", typeof(ParsableStructType?))).Value);
    }

    [Fact]
    public void StringToParsableClass()
    {
        var converter = new ObjectConverter();
        Assert.Equal(IPAddress.Parse("192.168.0.1"), converter.Convert("192.168.0.1", typeof(IPAddress)));
        Assert.Equal(IPEndPoint.Parse("127.0.0.1:80"), converter.Convert("127.0.0.1:80", typeof(IPEndPoint)));
        Assert.Null(converter.Convert("x", typeof(IPAddress)));
        Assert.False(converter.TryConvert("x", typeof(IPAddress), out _));
    }

    [Fact]
    public void ParsableIsPreferredToStringConstructor()
    {
        var converter = new ObjectConverter();
        var result = Assert.IsType<ParsableClassType>(converter.Convert("12", typeof(ParsableClassType)));
        Assert.Equal("12", result.Value);
        Assert.Same(CultureInfo.InvariantCulture, result.Culture);
        Assert.Null(converter.Convert("x", typeof(ParsableClassType)));
        Assert.False(converter.TryConvert("x", typeof(ParsableClassType), out _));
    }

    [Fact]
    public void NotStringToParsableIsNotUsed()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.CanConvert(typeof(DateTime), typeof(IPNetwork)));
        Assert.False(converter.CanConvert(typeof(string), typeof(IEnumerator<int>)));
    }

    [Fact]
    public void ThrowingTryParseFails()
    {
        var converter = new ObjectConverter();
        Assert.Equal(default(ThrowingParsableType), converter.Convert("1", typeof(ThrowingParsableType)));
        Assert.Null(converter.Convert("1", typeof(ThrowingParsableType?)));
        Assert.False(converter.TryConvert("1", typeof(ThrowingParsableType), out _));
        Assert.False(converter.TryConvert("1", typeof(ThrowingParsableType?), out _));

        string[] values = ["1"];
        Assert.False(converter.TryConvert(values, typeof(ThrowingParsableType[]), out _));
    }
}
#pragma warning restore CA2263
