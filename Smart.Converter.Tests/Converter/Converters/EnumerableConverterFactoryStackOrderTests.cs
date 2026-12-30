namespace Smart.Converter.Converters;

using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Globalization;

using Smart.Converter.Types;

#pragma warning disable CA2263
public sealed class EnumerableConverterFactoryStackOrderTests
{
    [Fact]
    public void StackToStackKeepsOrder()
    {
        var converter = new ObjectConverter();
        foreach (var source in (object[])[new Stack<int>([1, 2, 3]), new ConcurrentStack<int>([1, 2, 3]), ImmutableStack.Create(1, 2, 3), new DerivedStack([1, 2, 3])])
        {
            Assert.Equal([3, 2, 1], Assert.IsAssignableFrom<Stack<int>>(converter.Convert(source, typeof(Stack<int>))));
            Assert.Equal(["3", "2", "1"], Assert.IsType<Stack<string>>(converter.Convert(source, typeof(Stack<string>))));
            Assert.Equal([3, 2, 1], Assert.IsType<ConcurrentStack<int>>(converter.Convert(source, typeof(ConcurrentStack<int>))));
            Assert.Equal(["3", "2", "1"], Assert.IsType<ConcurrentStack<string>>(converter.Convert(source, typeof(ConcurrentStack<string>))));
        }
    }

    [Theory]
    [InlineData(64)]
    [InlineData(65)]
    [InlineData(1000)]
    public void LargeStackToStackKeepsOrder(int count)
    {
        var converter = new ObjectConverter();
        int[] values = [.. Enumerable.Range(1, count)];
        var expected = values.Reverse().ToArray();
        var expectedTexts = expected.Select(static x => x.ToString(CultureInfo.InvariantCulture)).ToArray();
        foreach (var source in (object[])[new Stack<int>(values), new ConcurrentStack<int>(values), ImmutableStack.Create(values)])
        {
            Assert.Equal(expected, Assert.IsType<Stack<int>>(converter.Convert(source, typeof(Stack<int>))));
            Assert.Equal(expectedTexts, Assert.IsType<Stack<string>>(converter.Convert(source, typeof(Stack<string>))));
            Assert.Equal(expected, Assert.IsType<ConcurrentStack<int>>(converter.Convert(source, typeof(ConcurrentStack<int>))));
            Assert.Equal(expectedTexts, Assert.IsType<ConcurrentStack<string>>(converter.Convert(source, typeof(ConcurrentStack<string>))));
        }
    }

    [Fact]
    public void EmptyStackToStack()
    {
        var converter = new ObjectConverter();
        Assert.Empty(Assert.IsType<Stack<string>>(converter.Convert(new Stack<int>(), typeof(Stack<string>))));
        Assert.Empty(Assert.IsType<ConcurrentStack<int>>(converter.Convert(new Stack<int>(), typeof(ConcurrentStack<int>))));
    }

    [Fact]
    public void StackElementFailure()
    {
        var converter = new ObjectConverter();
        var source = new Stack<string>(["1", "x", "3"]);
        Assert.Equal([3, 0, 1], Assert.IsType<Stack<int>>(converter.Convert(source, typeof(Stack<int>))));
        Assert.False(converter.TryConvert(source, typeof(Stack<int>), out _));
        Assert.False(converter.TryConvert(source, typeof(ConcurrentStack<int>), out _));
    }

    [Fact]
    public void StackToOtherCollectionKeepsEnumerationOrder()
    {
        var converter = new ObjectConverter();
        var source = new Stack<int>([1, 2, 3]);
        Assert.Equal([3, 2, 1], Assert.IsType<int[]>(converter.Convert(source, typeof(int[]))));
        Assert.Equal([3L, 2L, 1L], Assert.IsType<List<long>>(converter.Convert(source, typeof(List<long>))));
        Assert.Equal([3L, 2L, 1L], Assert.IsType<Queue<long>>(converter.Convert(source, typeof(Queue<long>))));
    }

    [Fact]
    public void OtherCollectionToStackPushesInEnumerationOrder()
    {
        var converter = new ObjectConverter();
        foreach (var source in (object[])[(int[])[1, 2, 3], (List<int>)[1, 2, 3], new Queue<int>([1, 2, 3])])
        {
            Assert.Equal([3, 2, 1], Assert.IsType<Stack<int>>(converter.Convert(source, typeof(Stack<int>))));
            Assert.Equal([3L, 2L, 1L], Assert.IsType<Stack<long>>(converter.Convert(source, typeof(Stack<long>))));
            Assert.Equal([3, 2, 1], Assert.IsType<ConcurrentStack<int>>(converter.Convert(source, typeof(ConcurrentStack<int>))));
            Assert.Equal([3L, 2L, 1L], Assert.IsType<ConcurrentStack<long>>(converter.Convert(source, typeof(ConcurrentStack<long>))));
        }
    }
}
#pragma warning restore CA2263
