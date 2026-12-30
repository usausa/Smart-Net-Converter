namespace Smart.Converter;

using System.Collections;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Text;

#pragma warning disable CA2263
public sealed class ObjectConverterCollectionTests
{
    [Theory]
    [InlineData(typeof(int[]))]
    [InlineData(typeof(string[]))]
    [InlineData(typeof(object[]))]
    [InlineData(typeof(List<int>))]
    [InlineData(typeof(List<string>))]
    [InlineData(typeof(IList<int>))]
    [InlineData(typeof(HashSet<int>))]
    [InlineData(typeof(Queue<int>))]
    [InlineData(typeof(Stack<int>))]
    [InlineData(typeof(LinkedList<int>))]
    [InlineData(typeof(ObservableCollection<int>))]
    [InlineData(typeof(ConcurrentBag<int>))]
    [InlineData(typeof(SortedSet<int>))]
    [InlineData(typeof(Dictionary<int, int>))]
    [InlineData(typeof(ArrayList))]
    [InlineData(typeof(BitArray))]
    public void SingleValueToCollectionIsNotSupported(Type targetType)
    {
        var converter = new ObjectConverter();
        foreach (var value in (object[])[3, -1, 3L, (byte)3, 3m, 3d, true, 'a', DayOfWeek.Monday, "123", "3"])
        {
            Assert.False(converter.CanConvert(value.GetType(), targetType));
            Assert.False(converter.CanConvert(value, targetType));
            Assert.False(converter.TryConvert(value, targetType, out var result));
            Assert.Null(result);
            Assert.Null(converter.CreateConverter(value.GetType(), targetType));
            Assert.Throws<ObjectConverterException>(() => converter.Convert(value, targetType));
        }
    }

    [Fact]
    public void StringToCharCollection()
    {
        var converter = new ObjectConverter();
        Assert.Equal(['1', '2'], Assert.IsType<char[]>(converter.Convert("12", typeof(char[]))));
        Assert.Equal(['1', '2'], Assert.IsType<List<char>>(converter.Convert("12", typeof(List<char>))));
        Assert.Equal(['1', '2'], Assert.IsType<char?[]>(converter.Convert("12", typeof(char?[]))));
        Assert.Equal(['1', '2'], Assert.IsType<SortedSet<char>>(converter.Convert("21", typeof(SortedSet<char>))));
    }

    [Fact]
    public void NullStringElementToDefault()
    {
        var converter = new ObjectConverter();
        Assert.Equal([1, 0, 3], Assert.IsType<int[]>(converter.Convert((string?[])["1", null, "3"], typeof(int[]))));
        Assert.Equal([1, null, 3], Assert.IsType<List<int?>>(converter.Convert((string?[])["1", null, "3"], typeof(List<int?>))));
        Assert.Equal([DayOfWeek.Monday, DayOfWeek.Sunday], Assert.IsType<DayOfWeek[]>(converter.Convert((string?[])["Monday", null], typeof(DayOfWeek[]))));
    }

    [Fact]
    public void CollectionConstructorWithCollectionParameter()
    {
        var converter = new ObjectConverter();
        Assert.Equal([1, 2], Assert.IsType<SortedSet<int>>(converter.Convert((int[])[2, 1], typeof(SortedSet<int>))));
        Assert.Equal([1, 2], Assert.IsType<SortedSet<int>>(converter.Convert((string[])["2", "1"], typeof(SortedSet<int>))));
        Assert.Equal(
            new Dictionary<int, string> { { 1, "a" } },
            Assert.IsType<Dictionary<int, string>>(converter.Convert((List<KeyValuePair<int, string>>)[new(1, "a")], typeof(Dictionary<int, string>))));
    }

    [Theory]
    [InlineData(typeof(int[]))]
    [InlineData(typeof(long[]))]
    [InlineData(typeof(long[,]))]
    [InlineData(typeof(int[,,]))]
    [InlineData(typeof(int[][]))]
    [InlineData(typeof(IEnumerable<int>))]
    [InlineData(typeof(List<int>))]
    [InlineData(typeof(List<long>))]
    [InlineData(typeof(HashSet<int>))]
    [InlineData(typeof(SortedSet<int>))]
    public void NotSingleDimensionalZeroBasedArrayIsNotSupportedAsSource(Type targetType)
    {
        var converter = new ObjectConverter();
        foreach (var value in (Array[])[Array.CreateInstanceFromArrayType(typeof(int[,]), 2, 2), Array.CreateInstance(typeof(int), [2], [1])])
        {
            Assert.False(converter.CanConvert(value.GetType(), targetType));
            Assert.False(converter.TryConvert(value, targetType, out var result));
            Assert.Null(result);
            Assert.Throws<ObjectConverterException>(() => converter.Convert(value, targetType));
        }
    }

    [Fact]
    public void NotSingleDimensionalZeroBasedArrayIsNotSupportedAsTarget()
    {
        var converter = new ObjectConverter();
        foreach (var value in (object[])[(int[])[1, 2], (List<int>)[1, 2]])
        {
            foreach (var targetType in (Type[])[typeof(int[,]), typeof(long[,]), typeof(long).MakeArrayType(1)])
            {
                Assert.False(converter.CanConvert(value.GetType(), targetType));
                Assert.False(converter.TryConvert(value, targetType, out var result));
                Assert.Null(result);
                Assert.Throws<ObjectConverterException>(() => converter.Convert(value, targetType));
            }
        }
    }

    [Fact]
    public void MultidimensionalArrayToAssignableType()
    {
        var converter = new ObjectConverter();
        var value = Array.CreateInstanceFromArrayType(typeof(int[,]), 2, 2);
        Assert.Same(value, converter.Convert(value, value.GetType()));
        Assert.Same(value, converter.Convert(value, typeof(object)));
        Assert.Same(value, converter.Convert(value, typeof(Array)));
    }

    [Fact]
    public void JaggedArrayToJaggedArray()
    {
        var converter = new ObjectConverter();
        Assert.Equal([[1L], [2L, 3L]], Assert.IsType<long[][]>(converter.Convert((int[][])[[1], [2, 3]], typeof(long[][]))));
    }

    [Fact]
    public void IntToNotCollectionConstructor()
    {
        var converter = new ObjectConverter();
        Assert.Equal(32, Assert.IsType<StringBuilder>(converter.Convert(32, typeof(StringBuilder))).Capacity);
        Assert.Equal("32", Assert.IsType<StringBuilder>(converter.Convert("32", typeof(StringBuilder))).ToString());
    }
}
#pragma warning restore CA2263
