namespace Smart.Converter.Converters;

using Smart.Converter.Types;

#pragma warning disable CA2263
public sealed class EnumConverterFactoryRangeTests
{
    [Fact]
    public void EnumToNumericOutOfRange()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(default(byte), converter.Convert(Enum2Type.Minus, typeof(byte)));
        Assert.Equal(default(ushort), converter.Convert(Enum2Type.Minus, typeof(ushort)));
        Assert.Equal(default(uint), converter.Convert(Enum2Type.Minus, typeof(uint)));
        Assert.Null(converter.Convert(Enum2Type.Minus, typeof(uint?)));
        Assert.Equal((byte)1, converter.Convert(Enum2Type.One, typeof(byte?)));
        Assert.True(converter.UsedOnly<EnumConverterFactory>());
    }

    [Fact]
    public void NumericToEnumOutOfRange()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(ByteEnumType.Zero, converter.Convert(256 + 1, typeof(ByteEnumType)));
        Assert.Null(converter.Convert(256 + 1, typeof(ByteEnumType?)));
        Assert.Equal(ByteEnumType.One, converter.Convert(1, typeof(ByteEnumType)));
        Assert.Equal(ByteEnumType.One, converter.Convert(1, typeof(ByteEnumType?)));
        Assert.Equal((ByteEnumType)255, converter.Convert(255, typeof(ByteEnumType)));
        Assert.True(converter.UsedOnly<EnumConverterFactory>());
    }

    [Fact]
    public void EnumToEnumOutOfRange()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(ByteEnumType.Zero, converter.Convert(Enum2Type.Minus, typeof(ByteEnumType)));
        Assert.Null(converter.Convert(Enum2Type.Minus, typeof(ByteEnumType?)));
        Assert.Equal(ByteEnumType.One, converter.Convert(Enum2Type.One, typeof(ByteEnumType)));
        Assert.Equal(Enum2Type.One, converter.Convert(ByteEnumType.One, typeof(Enum2Type?)));
        Assert.True(converter.UsedOnly<EnumConverterFactory>());
    }

    [Fact]
    public void NumericToEnumOfEachUnderlyingType()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(SByteEnumType.Min, converter.Convert((long)SByte.MinValue, typeof(SByteEnumType)));
        Assert.Equal(SByteEnumType.Max, converter.Convert((ulong)SByte.MaxValue, typeof(SByteEnumType)));
        Assert.Equal(ShortEnumType.Min, converter.Convert((long)Int16.MinValue, typeof(ShortEnumType)));
        Assert.Equal(ShortEnumType.Max, converter.Convert((ulong)Int16.MaxValue, typeof(ShortEnumType)));
        Assert.Equal((UShortEnumType)UInt16.MaxValue, converter.Convert((long)UInt16.MaxValue, typeof(UShortEnumType)));
        Assert.Equal((Enum2Type)Int32.MinValue, converter.Convert((long)Int32.MinValue, typeof(Enum2Type)));
        Assert.Equal(UIntEnumType.Max, converter.Convert((long)UInt32.MaxValue, typeof(UIntEnumType)));
        Assert.Equal(LongEnumType.Max, converter.Convert((ulong)Int64.MaxValue, typeof(LongEnumType)));
        Assert.Equal(LongEnumType.Zero, converter.Convert(UInt64.MaxValue, typeof(LongEnumType)));
        Assert.Equal((ULongEnumType)Int32.MaxValue, converter.Convert(Int32.MaxValue, typeof(ULongEnumType)));
        Assert.Equal(ULongEnumType.Zero, converter.Convert(-1, typeof(ULongEnumType)));
        Assert.True(converter.UsedOnly<EnumConverterFactory>());
    }

    [Fact]
    public void LongToULongEnumKeepsBits()
    {
        var converter = new ObjectConverter();
        Assert.Equal(ULongEnumType.Max, converter.Convert(-1L, typeof(ULongEnumType)));
        Assert.True(converter.TryConvert(-1L, typeof(ULongEnumType?), out var result));
        Assert.Equal(ULongEnumType.Max, result);
        Assert.Equal(default(long), converter.Convert(ULongEnumType.Max, typeof(long)));
    }

    [Fact]
    public void TryConvertOutOfRangeFails()
    {
        var converter = new ObjectConverter();
        (object, Type)[] outOfRangeValues =
        [
            (Enum2Type.Minus, typeof(byte)),
            (Enum2Type.Minus, typeof(uint?)),
            (257, typeof(ByteEnumType)),
            (257, typeof(ByteEnumType?)),
            (Enum2Type.Minus, typeof(ByteEnumType)),
            (Enum2Type.Minus, typeof(ByteEnumType?))
        ];
        foreach (var (source, targetType) in outOfRangeValues)
        {
            Assert.False(converter.TryConvert(source, targetType, out var result));
            Assert.Null(result);
        }
    }

    [Fact]
    public void TryConvertInRangeSucceeds()
    {
        var converter = new ObjectConverter();
        (object, Type, object)[] values =
        [
            (Enum2Type.One, typeof(byte), (byte)1),
            (Enum2Type.Minus, typeof(long), -1L),
            (1, typeof(ByteEnumType), ByteEnumType.One),
            (1, typeof(ByteEnumType?), ByteEnumType.One),
            (Enum2Type.One, typeof(ByteEnumType), ByteEnumType.One),
            (ByteEnumType.One, typeof(Enum2Type?), Enum2Type.One),
            (Enum2Type.One, typeof(string), "One")
        ];
        foreach (var (source, targetType, expected) in values)
        {
            Assert.True(converter.TryConvert(source, targetType, out var result));
            Assert.Equal(expected, result);
        }
    }
}
#pragma warning restore CA2263
