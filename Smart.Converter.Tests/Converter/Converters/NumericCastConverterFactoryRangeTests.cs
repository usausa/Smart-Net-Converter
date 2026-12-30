namespace Smart.Converter.Converters;

using System.Numerics;

#pragma warning disable CA2263
public sealed class NumericCastConverterFactoryRangeTests
{
    private static readonly (Type Type, Type NullableType, BigInteger Min, BigInteger Max, Func<BigInteger, object> Create)[] IntegerTypes =
    [
        (typeof(byte), typeof(byte?), Byte.MinValue, Byte.MaxValue, static x => (byte)x),
        (typeof(sbyte), typeof(sbyte?), SByte.MinValue, SByte.MaxValue, static x => (sbyte)x),
        (typeof(short), typeof(short?), Int16.MinValue, Int16.MaxValue, static x => (short)x),
        (typeof(ushort), typeof(ushort?), UInt16.MinValue, UInt16.MaxValue, static x => (ushort)x),
        (typeof(int), typeof(int?), Int32.MinValue, Int32.MaxValue, static x => (int)x),
        (typeof(uint), typeof(uint?), UInt32.MinValue, UInt32.MaxValue, static x => (uint)x),
        (typeof(long), typeof(long?), Int64.MinValue, Int64.MaxValue, static x => (long)x),
        (typeof(ulong), typeof(ulong?), UInt64.MinValue, UInt64.MaxValue, static x => (ulong)x),
        (typeof(char), typeof(char?), Char.MinValue, Char.MaxValue, static x => (char)(ushort)x)
    ];

    private static readonly BigInteger[] BoundaryValues = IntegerTypes
        .SelectMany(static x => (BigInteger[])[x.Min - 1, x.Min, x.Min + 1, x.Max - 1, x.Max, x.Max + 1])
        .Concat([-1, 0, 1, 300, 65792])
        .Distinct()
        .ToArray();

    [Fact]
    public void IntegerToIntegerBoundary()
    {
        foreach (var source in IntegerTypes)
        {
            foreach (var value in BoundaryValues.Where(x => (x >= source.Min) && (x <= source.Max)))
            {
                AssertInteger(source.Create(value), value);
            }
        }
    }

    [Fact]
    public void DoubleToIntegerBoundary()
    {
        foreach (var value in BoundaryValues.Select(static x => (double)x))
        {
            foreach (var source in (double[])[value, value - 0.5, value + 0.5, Math.BitDecrement(value), Math.BitIncrement(value)])
            {
                AssertInteger(source, new BigInteger(source));
            }
        }

        foreach (var source in (double[])[Double.NaN, Double.PositiveInfinity, Double.NegativeInfinity])
        {
            AssertInteger(source, null);
        }
    }

    [Fact]
    public void FloatToIntegerBoundary()
    {
        foreach (var value in BoundaryValues.Select(static x => (float)x))
        {
            foreach (var source in (float[])[value, value - 0.5f, value + 0.5f, MathF.BitDecrement(value), MathF.BitIncrement(value)])
            {
                AssertInteger(source, new BigInteger(source));
            }
        }

        foreach (var source in (float[])[Single.NaN, Single.PositiveInfinity, Single.NegativeInfinity])
        {
            AssertInteger(source, null);
        }
    }

    [Fact]
    public void LongToULongKeepsBits()
    {
        var converter = new ObjectConverter();
        Assert.Equal(UInt64.MaxValue, converter.Convert(-1L, typeof(ulong)));
        Assert.Equal(9223372036854775808UL, converter.Convert(Int64.MinValue, typeof(ulong?)));
        Assert.True(converter.TryConvert(-1L, typeof(ulong), out var result));
        Assert.Equal(UInt64.MaxValue, result);
    }

    [Fact]
    public void DoubleToFloatOutOfRangeIsInfinity()
    {
        var converter = new ObjectConverter();
        Assert.Equal(Single.PositiveInfinity, converter.Convert(Double.MaxValue, typeof(float)));
        Assert.True(converter.TryConvert(Double.MinValue, typeof(float), out var result));
        Assert.Equal(Single.NegativeInfinity, result);
    }

    private static void AssertInteger(object source, BigInteger? value)
    {
        var converter = new ObjectConverter();
        foreach (var target in IntegerTypes.Where(x => (x.Type != source.GetType()) && ((source is not long) || (x.Type != typeof(ulong)))))
        {
            var expected = (value >= target.Min) && (value <= target.Max) ? target.Create(value.Value) : null;
            var message = $"{source.GetType().Name} {source} to {target.Type.Name}";
            Assert.True(Equals(expected ?? target.Create(0), converter.Convert(source, target.Type)), message);
            Assert.True(Equals(expected, converter.Convert(source, target.NullableType)), message);
            Assert.True((expected is not null) == converter.TryConvert(source, target.Type, out var result), message);
            Assert.True(Equals(expected, result), message);
            Assert.True((expected is not null) == converter.TryConvert(source, target.NullableType, out result), message);
            Assert.True(Equals(expected, result), message);
        }
    }
}
#pragma warning restore CA2263
