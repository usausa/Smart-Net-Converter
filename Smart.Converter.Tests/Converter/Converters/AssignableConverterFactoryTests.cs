namespace Smart.Converter.Converters;

using System.Collections;
using System.Numerics;

using Smart.Converter.Types;

#pragma warning disable CA2263
public sealed class AssignableConverterFactoryTests
{
    [Fact]
    public void Assignable()
    {
        var converter = new TestObjectConverter();
        var instance = new DeliveredType();
        Assert.Same(instance, converter.Convert(instance, typeof(BaseType)));
        Assert.True(converter.UsedOnly<AssignableConverterFactory>());
    }

    [Fact]
    public void NotAssignable()
    {
        var converter = new TestObjectConverter();
        Assert.Throws<ObjectConverterException>(() => converter.Convert(new BaseType(), typeof(DeliveredType)));
    }

    [Fact]
    public void ArrayOfOtherValueTypeIsConvertedByElement()
    {
        var converter = new ObjectConverter();
        int[] invalid = [-1, 2];
        int[] valid = [1, 2];
        byte[] bytes = [200, 1];
        uint[] enums = [5];
        Assert.Equal([0u, 2u], Assert.IsType<uint[]>(converter.Convert(invalid, typeof(uint[]))));
        Assert.Equal([0, 1], Assert.IsType<sbyte[]>(converter.Convert(bytes, typeof(sbyte[]))));
        Assert.Equal([0u, 2u], Assert.IsAssignableFrom<IEnumerable<uint>>(converter.Convert(invalid, typeof(IEnumerable<uint>))));
        Assert.Equal([DayOfWeek.Friday], Assert.IsType<DayOfWeek[]>(converter.Convert(enums, typeof(DayOfWeek[]))));

        var jagged = Assert.IsType<uint[][]>(converter.Convert(new[] { invalid }, typeof(uint[][])));
        Assert.Equal([0u, 2u], Assert.IsType<uint[]>(Assert.Single(jagged)));

        Assert.False(converter.TryConvert(invalid, typeof(uint[]), out _));
        Assert.False(converter.TryConvert(new[] { invalid }, typeof(uint[][]), out _));
        Assert.True(converter.TryConvert(valid, typeof(uint[]), out var result));
        Assert.Equal([1u, 2u], Assert.IsType<uint[]>(result));
    }

    [Fact]
    public void ArrayOfOtherValueTypeToConstructorIsConvertedByElement()
    {
        var converter = new ObjectConverter();
        int[] invalid = [-1, 2];
        Assert.Equal([0u, 2u], Assert.IsType<SortedSet<uint>>(converter.Convert(invalid, typeof(SortedSet<uint>))));
        Assert.Equal([0u, 2u], Assert.IsType<ArraySegment<uint>>(converter.Convert(invalid, typeof(ArraySegment<uint>))));
        Assert.Equal([0u, 2u], Assert.IsType<ArrayConstructorType>(converter.Convert(invalid, typeof(ArrayConstructorType))).Values);
        foreach (var type in (Type[])[typeof(SortedSet<uint>), typeof(ArraySegment<uint>), typeof(ReadOnlyMemory<uint>), typeof(ArrayConstructorType)])
        {
            Assert.False(converter.TryConvert(invalid, type, out _));
        }

        Assert.Same(invalid, Assert.IsType<ArraySegment<int>>(converter.Convert(invalid, typeof(ArraySegment<int>))).Array);
    }

    [Fact]
    public void ArrayOfOtherValueTypeUsesMatchingConstructor()
    {
        var converter = new ObjectConverter();
        sbyte[] bytes = [1, 1, 0, 0];
        uint[] bits = [1, 2, 3];
        int[] values = [1, 2];
        Assert.Equal(new BigInteger(257), converter.Convert(bytes, typeof(BigInteger)));
        Assert.True(converter.TryConvert(bytes, typeof(BigInteger), out var number));
        Assert.Equal(new BigInteger(257), number);
        Assert.Equal(96, Assert.IsType<BitArray>(converter.Convert(bits, typeof(BitArray))).Length);
        Assert.True(converter.TryConvert(bits, typeof(BitArray), out var array));
        Assert.Equal(96, Assert.IsType<BitArray>(array).Length);
        Assert.Equal("2", Assert.IsType<StringOrArrayConstructorType>(converter.Convert(values, typeof(StringOrArrayConstructorType))).Value);

        sbyte[] invalid = [-1, 1];
        Assert.False(converter.TryConvert(invalid, typeof(BigInteger), out _));
    }

    [Fact]
    public void ArrayOfSameUnderlyingTypeIsSameInstance()
    {
        var converter = new TestObjectConverter();
        var values = new[] { 1, 2 };
        foreach (var type in (Type[])[typeof(IReadOnlyList<int>), typeof(IEnumerable<int>), typeof(IList), typeof(Array), typeof(DayOfWeek[]), typeof(IEnumerable<DayOfWeek>)])
        {
            Assert.Same(values, converter.Convert(values, type));
        }

        var strings = new[] { "a" };
        Assert.Same(strings, converter.Convert(strings, typeof(object[])));
        Assert.Same(strings, converter.Convert(strings, typeof(IEnumerable<object>)));

        var jagged = new[] { values };
        Assert.Same(jagged, converter.Convert(jagged, typeof(IEnumerable<int>[])));
        Assert.Same(jagged, converter.Convert(jagged, typeof(DayOfWeek[][])));
        Assert.True(converter.UsedOnly<AssignableConverterFactory>());
    }
}
#pragma warning restore CA2263
