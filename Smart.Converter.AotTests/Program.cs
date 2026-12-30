using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;
using System.Numerics;
using System.Runtime.CompilerServices;

using Smart.Converter;
using Smart.Converter.AotTests;
using Smart.Converter.Converters;

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        Console.Error.WriteLine($"FAIL: {message}");
        Environment.Exit(1);
    }
}

static void AssertConvert<T>(ObjectConverter converter, object value, T expected)
{
    var name = $"{value.GetType()} to {typeof(T)}";
    Assert(converter.CanConvert<T>(value), $"CanConvert {name}");
    Assert(Equals(converter.Convert<T>(value), expected), $"Convert {name}");
    Assert(converter.TryConvert(value, typeof(T), out var result) && Equals(result, expected), $"TryConvert {name}");
}

static void AssertCollection<TCollection, TElement, TResult>(ObjectConverter converter, object value, params TElement[] expected)
    where TCollection : IEnumerable<TElement>
{
    var name = $"{value.GetType()} to {typeof(TCollection)}";
    Assert(converter.Convert<TCollection>(value) is TResult converted && ((IEnumerable<TElement>)converted).SequenceEqual(expected), $"Convert {name}");
    Assert(converter.TryConvert(value, typeof(TCollection), out var result) && (result is TResult) && ((IEnumerable<TElement>)result).SequenceEqual(expected), $"TryConvert {name}");
}

static void AssertFailure<T>(ObjectConverter converter, object value)
{
    Assert(Equals(converter.Convert<T>(value), default(T)), $"Convert failure {value.GetType()} to {typeof(T)}");
    Assert(!converter.TryConvert(value, typeof(T), out _), $"TryConvert failure {value.GetType()} to {typeof(T)}");
}

static void AssertWithoutReflection(ObjectConverter converter)
{
    AssertConvert(converter, "123", 123);
    AssertConvert(converter, "123", (int?)123);
    AssertConvert(converter, 12.3, 12);
    AssertConvert(converter, "1.5", 1.5m);
    AssertConvert(converter, "99", new BigInteger(99));
    AssertConvert(converter, 5, "5");
    AssertConvert(converter, "true", true);
    AssertConvert(converter, "2000-01-02", new DateTime(2000, 1, 2));
    AssertConvert(converter, "2000-01-02", new DateOnly(2000, 1, 2));
    AssertConvert(converter, new DateTime(2000, 1, 2), "2000-01-02T00:00:00.0000000");
    AssertConvert(converter, "00000001-0000-0000-0000-000000000000", new Guid(1, 0, 0, new byte[8]));
    AssertConvert(converter, "High", Rank.High);
    AssertConvert(converter, "High", (Rank?)Rank.High);
    AssertConvert(converter, Rank.High, "High");
    AssertConvert(converter, 1, Rank.High);
    AssertConvert(converter, Rank.High, 1L);
    AssertConvert(converter, Rank.High, DayOfWeek.Monday);
    AssertFailure<int>(converter, "x");
    AssertFailure<byte>(converter, 300);
    AssertFailure<Rank>(converter, "x");
}

Console.WriteLine("Smart.Converter AOT smoke tests starting...");
Assert(!RuntimeFeature.IsDynamicCodeSupported, "IsDynamicCodeSupported");

//--------------------------------------------------------------------------------
// Default
//--------------------------------------------------------------------------------
{
    var converter = Converters.GetDefault();
    AssertWithoutReflection(converter);
    AssertConvert(converter, "1.5", (Half)1.5);
    AssertConvert(converter, "127.0.0.1", IPAddress.Loopback);
    Console.WriteLine("  [OK] Default");
}

//--------------------------------------------------------------------------------
// Collection
//--------------------------------------------------------------------------------
{
    var converter = Converters.GetDefault();
    string[] values = ["1", "2", "3"];
    string[] names = ["Low", "High"];
    string[] invalid = ["1", "x"];
    AssertCollection<int[], int, int[]>(converter, values, 1, 2, 3);
    AssertCollection<int[], int, int[]>(converter, new List<int> { 1, 2 }, 1, 2);
    AssertCollection<Rank[], Rank, Rank[]>(converter, names, Rank.Low, Rank.High);
    AssertCollection<List<int>, int, List<int>>(converter, values, 1, 2, 3);
    AssertCollection<IList<int>, int, List<int>>(converter, values, 1, 2, 3);
    AssertCollection<IReadOnlyList<int>, int, ReadOnlyCollection<int>>(converter, values, 1, 2, 3);
    AssertCollection<HashSet<string>, string, HashSet<string>>(converter, values, "1", "2", "3");
    AssertCollection<LinkedList<int>, int, LinkedList<int>>(converter, values, 1, 2, 3);
    AssertCollection<Queue<int>, int, Queue<int>>(converter, values, 1, 2, 3);
    AssertCollection<Stack<int>, int, Stack<int>>(converter, values, 3, 2, 1);
    AssertCollection<Stack<int>, int, Stack<int>>(converter, new Stack<string>(values), 3, 2, 1);
    AssertCollection<ObservableCollection<int>, int, ObservableCollection<int>>(converter, values, 1, 2, 3);
    AssertCollection<ReadOnlyObservableCollection<int>, int, ReadOnlyObservableCollection<int>>(converter, values, 1, 2, 3);
    AssertCollection<ConcurrentQueue<int>, int, ConcurrentQueue<int>>(converter, values, 1, 2, 3);
    AssertCollection<ConcurrentStack<int>, int, ConcurrentStack<int>>(converter, values, 3, 2, 1);
    AssertCollection<ConcurrentBag<int>, int, ConcurrentBag<int>>(converter, values, 3, 2, 1);
    Assert(!converter.TryConvert(invalid, typeof(List<int>), out _), "TryConvert element failure");
    Console.WriteLine("  [OK] Collection");
}

//--------------------------------------------------------------------------------
// ValueHolder
//--------------------------------------------------------------------------------
{
    var converter = Converters.GetDefault();
    AssertConvert(converter, new Holder<int> { Value = 3 }, 3);
    AssertConvert(converter, new Holder<int> { Value = 3 }, "3");
    AssertConvert(converter, new Holder<string> { Value = "3" }, 3);
    Assert(!converter.TryConvert(new Holder<string> { Value = "x" }, typeof(int), out _), "TryConvert holder failure");
    Console.WriteLine("  [OK] ValueHolder");
}

//--------------------------------------------------------------------------------
// Constructor / Operator / IParsable
//--------------------------------------------------------------------------------
{
    var converter = Converters.GetDefault();
    AssertConvert(converter, 3L, new Distance(3));
    AssertConvert(converter, 3, new Distance(3));
    AssertConvert(converter, 3, (Weight)3);
    AssertConvert(converter, (Weight)3, 3);
    AssertConvert(converter, "3", new Code(3));
    AssertConvert(converter, "3", (Code?)new Code(3));
    AssertFailure<Code>(converter, "x");
    Console.WriteLine("  [OK] Constructor / Operator / IParsable");
}

//--------------------------------------------------------------------------------
// Without reflection
//--------------------------------------------------------------------------------
{
    var converter = new ObjectConverter(
    [
        new DelegateConverterFactory<string, Money>(Money.Parse),
        new DelegateConverterFactory<IEnumerable<string>, List<int>>(static x => [.. x.Select(static y => Int32.Parse(y, CultureInfo.InvariantCulture))]),
        .. DefaultObjectFactories.CreateWithoutReflection()
    ]);
    string[] values = ["1", "2"];
    AssertWithoutReflection(converter);
    AssertConvert(converter, "1.5", new Money(1.5m));
    AssertConvert(converter, "1.5", (Money?)new Money(1.5m));
    AssertFailure<Money>(converter, "x");
    AssertCollection<List<int>, int, List<int>>(converter, values, 1, 2);
    Assert(!converter.CanConvert(typeof(string[]), typeof(HashSet<int>)), "CanConvert collection without reflection");
    Console.WriteLine("  [OK] Without reflection");
}

Console.WriteLine("All AOT smoke tests passed.");
