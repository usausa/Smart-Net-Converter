namespace Smart.Converter.Converters;

#pragma warning disable CA2263
public sealed class NumericCastConverterFactoryFromLongTests
{
    [Fact]
    public void LongToByte()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(byte), converter.Convert(Int64.MinValue, typeof(byte)));
        Assert.Equal(default(byte), converter.Convert(Int64.MaxValue, typeof(byte)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToNullableByte()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int64.MinValue, typeof(byte?)));
        Assert.Null(converter.Convert(Int64.MaxValue, typeof(byte?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToSByte()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(sbyte), converter.Convert(Int64.MinValue, typeof(sbyte)));
        Assert.Equal(default(sbyte), converter.Convert(Int64.MaxValue, typeof(sbyte)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToNullableSByte()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int64.MinValue, typeof(sbyte?)));
        Assert.Null(converter.Convert(Int64.MaxValue, typeof(sbyte?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToShort()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(short), converter.Convert(Int64.MinValue, typeof(short)));
        Assert.Equal(default(short), converter.Convert(Int64.MaxValue, typeof(short)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToNullableShort()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int64.MinValue, typeof(short?)));
        Assert.Null(converter.Convert(Int64.MaxValue, typeof(short?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToUShort()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(ushort), converter.Convert(Int64.MinValue, typeof(ushort)));
        Assert.Equal(default(ushort), converter.Convert(Int64.MaxValue, typeof(ushort)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToNullableUShort()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int64.MinValue, typeof(ushort?)));
        Assert.Null(converter.Convert(Int64.MaxValue, typeof(ushort?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(int), converter.Convert(Int64.MinValue, typeof(int)));
        Assert.Equal(default(int), converter.Convert(Int64.MaxValue, typeof(int)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToNullableInt()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int64.MinValue, typeof(int?)));
        Assert.Null(converter.Convert(Int64.MaxValue, typeof(int?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToUInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(uint), converter.Convert(Int64.MinValue, typeof(uint)));
        Assert.Equal(default(uint), converter.Convert(Int64.MaxValue, typeof(uint)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToNullableUInt()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int64.MinValue, typeof(uint?)));
        Assert.Null(converter.Convert(Int64.MaxValue, typeof(uint?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToULong()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(9223372036854775808UL, converter.Convert(Int64.MinValue, typeof(ulong)));
        Assert.Equal(9223372036854775807UL, converter.Convert(Int64.MaxValue, typeof(ulong)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToNullableULong()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(9223372036854775808UL, converter.Convert(Int64.MinValue, typeof(ulong?)));
        Assert.Equal(9223372036854775807UL, converter.Convert(Int64.MaxValue, typeof(ulong?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToChar()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(char), converter.Convert(Int64.MinValue, typeof(char)));
        Assert.Equal(default(char), converter.Convert(Int64.MaxValue, typeof(char)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToNullableChar()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int64.MinValue, typeof(char?)));
        Assert.Null(converter.Convert(Int64.MaxValue, typeof(char?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToDouble()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-9223372036854775808d, converter.Convert(Int64.MinValue, typeof(double)));
        Assert.Equal(9223372036854775807d, converter.Convert(Int64.MaxValue, typeof(double)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToNullableDouble()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-9223372036854775808d, converter.Convert(Int64.MinValue, typeof(double?)));
        Assert.Equal(9223372036854775807d, converter.Convert(Int64.MaxValue, typeof(double?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToFloat()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-9223372036854775808f, converter.Convert(Int64.MinValue, typeof(float)));
        Assert.Equal(9223372036854775807f, converter.Convert(Int64.MaxValue, typeof(float)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void LongToNullableFloat()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-9223372036854775808f, converter.Convert(Int64.MinValue, typeof(float?)));
        Assert.Equal(9223372036854775807f, converter.Convert(Int64.MaxValue, typeof(float?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }
}
#pragma warning restore CA2263
