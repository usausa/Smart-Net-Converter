namespace Smart.Converter.Converters;

#pragma warning disable CA2263
public sealed class NumericCastConverterFactoryFromFloatTests
{
    [Fact]
    public void FloatToByte()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(byte), converter.Convert(Single.MinValue, typeof(byte)));
        Assert.Equal(default(byte), converter.Convert(Single.MaxValue, typeof(byte)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToNullableByte()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Single.MinValue, typeof(byte?)));
        Assert.Null(converter.Convert(Single.MaxValue, typeof(byte?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToSByte()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(sbyte), converter.Convert(Single.MinValue, typeof(sbyte)));
        Assert.Equal(default(sbyte), converter.Convert(Single.MaxValue, typeof(sbyte)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToNullableSByte()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Single.MinValue, typeof(sbyte?)));
        Assert.Null(converter.Convert(Single.MaxValue, typeof(sbyte?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToShort()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(short), converter.Convert(Single.MinValue, typeof(short)));
        Assert.Equal(default(short), converter.Convert(Single.MaxValue, typeof(short)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToNullableShort()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Single.MinValue, typeof(short?)));
        Assert.Null(converter.Convert(Single.MaxValue, typeof(short?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToUShort()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(ushort), converter.Convert(Single.MinValue, typeof(ushort)));
        Assert.Equal(default(ushort), converter.Convert(Single.MaxValue, typeof(ushort)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToNullableUShort()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Single.MinValue, typeof(ushort?)));
        Assert.Null(converter.Convert(Single.MaxValue, typeof(ushort?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(int), converter.Convert(Single.MinValue, typeof(int)));
        Assert.Equal(default(int), converter.Convert(Single.MaxValue, typeof(int)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToNullableInt()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Single.MinValue, typeof(int?)));
        Assert.Null(converter.Convert(Single.MaxValue, typeof(int?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToUInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(uint), converter.Convert(Single.MinValue, typeof(uint)));
        Assert.Equal(default(uint), converter.Convert(Single.MaxValue, typeof(uint)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToNullableUInt()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Single.MinValue, typeof(uint?)));
        Assert.Null(converter.Convert(Single.MaxValue, typeof(uint?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToLong()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(long), converter.Convert(Single.MinValue, typeof(long)));
        Assert.Equal(default(long), converter.Convert(Single.MaxValue, typeof(long)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToNullableLong()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Single.MinValue, typeof(long?)));
        Assert.Null(converter.Convert(Single.MaxValue, typeof(long?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToULong()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(ulong), converter.Convert(Single.MinValue, typeof(ulong)));
        Assert.Equal(default(ulong), converter.Convert(Single.MaxValue, typeof(ulong)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToNullableULong()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Single.MinValue, typeof(ulong?)));
        Assert.Null(converter.Convert(Single.MaxValue, typeof(ulong?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToChar()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(char), converter.Convert(Single.MinValue, typeof(char)));
        Assert.Equal(default(char), converter.Convert(Single.MaxValue, typeof(char)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToNullableChar()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Single.MinValue, typeof(char?)));
        Assert.Null(converter.Convert(Single.MaxValue, typeof(char?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToFloat()
    {
        var converter = new TestObjectConverter();
        Assert.Equal((double)Single.MinValue, converter.Convert(Single.MinValue, typeof(double)));
        Assert.Equal((double)Single.MaxValue, converter.Convert(Single.MaxValue, typeof(double)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void FloatToNullableFloat()
    {
        var converter = new TestObjectConverter();
        Assert.Equal((double)Single.MinValue, converter.Convert(Single.MinValue, typeof(double?)));
        Assert.Equal((double)Single.MaxValue, converter.Convert(Single.MaxValue, typeof(double?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }
}
#pragma warning restore CA2263
