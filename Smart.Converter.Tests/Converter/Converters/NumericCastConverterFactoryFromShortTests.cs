namespace Smart.Converter.Converters;

#pragma warning disable CA2263
public sealed class NumericCastConverterFactoryFromShortTests
{
    [Fact]
    public void ShortToByte()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(byte), converter.Convert(Int16.MinValue, typeof(byte)));
        Assert.Equal(default(byte), converter.Convert(Int16.MaxValue, typeof(byte)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToNullableByte()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int16.MinValue, typeof(byte?)));
        Assert.Null(converter.Convert(Int16.MaxValue, typeof(byte?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToSByte()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(sbyte), converter.Convert(Int16.MinValue, typeof(sbyte)));
        Assert.Equal(default(sbyte), converter.Convert(Int16.MaxValue, typeof(sbyte)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToNullableSByte()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int16.MinValue, typeof(sbyte?)));
        Assert.Null(converter.Convert(Int16.MaxValue, typeof(sbyte?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToUShort()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(ushort), converter.Convert(Int16.MinValue, typeof(ushort)));
        Assert.Equal((ushort)32767, converter.Convert(Int16.MaxValue, typeof(ushort)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToNullableUShort()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int16.MinValue, typeof(ushort?)));
        Assert.Equal((ushort)32767, converter.Convert(Int16.MaxValue, typeof(ushort?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-32768, converter.Convert(Int16.MinValue, typeof(int)));
        Assert.Equal(32767, converter.Convert(Int16.MaxValue, typeof(int)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToNullableInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-32768, converter.Convert(Int16.MinValue, typeof(int?)));
        Assert.Equal(32767, converter.Convert(Int16.MaxValue, typeof(int?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToUInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(uint), converter.Convert(Int16.MinValue, typeof(uint)));
        Assert.Equal(32767U, converter.Convert(Int16.MaxValue, typeof(uint)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToNullableUInt()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int16.MinValue, typeof(uint?)));
        Assert.Equal(32767U, converter.Convert(Int16.MaxValue, typeof(uint?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToLong()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-32768L, converter.Convert(Int16.MinValue, typeof(long)));
        Assert.Equal(32767L, converter.Convert(Int16.MaxValue, typeof(long)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToNullableLong()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-32768L, converter.Convert(Int16.MinValue, typeof(long?)));
        Assert.Equal(32767L, converter.Convert(Int16.MaxValue, typeof(long?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToULong()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(ulong), converter.Convert(Int16.MinValue, typeof(ulong)));
        Assert.Equal(32767UL, converter.Convert(Int16.MaxValue, typeof(ulong)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToNullableULong()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int16.MinValue, typeof(ulong?)));
        Assert.Equal(32767UL, converter.Convert(Int16.MaxValue, typeof(ulong?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToChar()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(char), converter.Convert(Int16.MinValue, typeof(char)));
        Assert.Equal((char)32767, converter.Convert(Int16.MaxValue, typeof(char)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToNullableChar()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Int16.MinValue, typeof(char?)));
        Assert.Equal((char)32767, converter.Convert(Int16.MaxValue, typeof(char?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToDouble()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-32768d, converter.Convert(Int16.MinValue, typeof(double)));
        Assert.Equal(32767d, converter.Convert(Int16.MaxValue, typeof(double)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToNullableDouble()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-32768d, converter.Convert(Int16.MinValue, typeof(double?)));
        Assert.Equal(32767d, converter.Convert(Int16.MaxValue, typeof(double?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToFloat()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-32768f, converter.Convert(Int16.MinValue, typeof(float)));
        Assert.Equal(32767f, converter.Convert(Int16.MaxValue, typeof(float)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void ShortToNullableFloat()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(-32768f, converter.Convert(Int16.MinValue, typeof(float?)));
        Assert.Equal(32767f, converter.Convert(Int16.MaxValue, typeof(float?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }
}
#pragma warning restore CA2263
