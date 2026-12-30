namespace Smart.Converter.Converters;

#pragma warning disable CA2263
public sealed class NumericCastConverterFactoryFromDoubleTests
{
    [Fact]
    public void DoubleToByte()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(byte), converter.Convert(Double.MinValue, typeof(byte)));
        Assert.Equal(default(byte), converter.Convert(Double.MaxValue, typeof(byte)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToNullableByte()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Double.MinValue, typeof(byte?)));
        Assert.Null(converter.Convert(Double.MaxValue, typeof(byte?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToSByte()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(sbyte), converter.Convert(Double.MinValue, typeof(sbyte)));
        Assert.Equal(default(sbyte), converter.Convert(Double.MaxValue, typeof(sbyte)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToNullableSByte()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Double.MinValue, typeof(sbyte?)));
        Assert.Null(converter.Convert(Double.MaxValue, typeof(sbyte?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToShort()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(short), converter.Convert(Double.MinValue, typeof(short)));
        Assert.Equal(default(short), converter.Convert(Double.MaxValue, typeof(short)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToNullableShort()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Double.MinValue, typeof(short?)));
        Assert.Null(converter.Convert(Double.MaxValue, typeof(short?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToUShort()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(ushort), converter.Convert(Double.MinValue, typeof(ushort)));
        Assert.Equal(default(ushort), converter.Convert(Double.MaxValue, typeof(ushort)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToNullableUShort()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Double.MinValue, typeof(ushort?)));
        Assert.Null(converter.Convert(Double.MaxValue, typeof(ushort?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(int), converter.Convert(Double.MinValue, typeof(int)));
        Assert.Equal(default(int), converter.Convert(Double.MaxValue, typeof(int)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToNullableInt()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Double.MinValue, typeof(int?)));
        Assert.Null(converter.Convert(Double.MaxValue, typeof(int?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToUInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(uint), converter.Convert(Double.MinValue, typeof(uint)));
        Assert.Equal(default(uint), converter.Convert(Double.MaxValue, typeof(uint)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToNullableUInt()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Double.MinValue, typeof(uint?)));
        Assert.Null(converter.Convert(Double.MaxValue, typeof(uint?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToLong()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(long), converter.Convert(Double.MinValue, typeof(long)));
        Assert.Equal(default(long), converter.Convert(Double.MaxValue, typeof(long)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToNullableLong()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Double.MinValue, typeof(long?)));
        Assert.Null(converter.Convert(Double.MaxValue, typeof(long?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToULong()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(ulong), converter.Convert(Double.MinValue, typeof(ulong)));
        Assert.Equal(default(ulong), converter.Convert(Double.MaxValue, typeof(ulong)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToNullableULong()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Double.MinValue, typeof(ulong?)));
        Assert.Null(converter.Convert(Double.MaxValue, typeof(ulong?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToChar()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(char), converter.Convert(Double.MinValue, typeof(char)));
        Assert.Equal(default(char), converter.Convert(Double.MaxValue, typeof(char)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToNullableChar()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert(Double.MinValue, typeof(char?)));
        Assert.Null(converter.Convert(Double.MaxValue, typeof(char?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToFloat()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(Single.NegativeInfinity, converter.Convert(Double.MinValue, typeof(float)));
        Assert.Equal(Single.PositiveInfinity, converter.Convert(Double.MaxValue, typeof(float)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }

    [Fact]
    public void DoubleToNullableFloat()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(Single.NegativeInfinity, converter.Convert(Double.MinValue, typeof(float?)));
        Assert.Equal(Single.PositiveInfinity, converter.Convert(Double.MaxValue, typeof(float?)));
        Assert.True(converter.UsedOnly<NumericCastConverterFactory>());
    }
}
#pragma warning restore CA2263
