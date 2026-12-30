namespace Smart.Converter;

using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Numerics;

using Smart.ComponentModel;
using Smart.Converter.Types;

#pragma warning disable CA2263
public sealed class ObjectConverterTryConvertTests
{
    //--------------------------------------------------------------------------------
    // Null
    //--------------------------------------------------------------------------------

    [Fact]
    public void NullToValueTypeFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert(null, typeof(int), out var result));
        Assert.Null(result);
    }

    [Fact]
    public void NullToNullableSucceeds()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert(null, typeof(int?), out var result));
        Assert.Null(result);
    }

    [Fact]
    public void NullToReferenceTypeSucceeds()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert(null, typeof(string), out var result));
        Assert.Null(result);
    }

    //--------------------------------------------------------------------------------
    // Empty
    //--------------------------------------------------------------------------------

    [Fact]
    public void EmptyToValueTypeFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert(string.Empty, typeof(int), out var result));
        Assert.Null(result);
    }

    [Fact]
    public void EmptyToNullableSucceeds()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert(string.Empty, typeof(int?), out var result));
        Assert.Null(result);
    }

    [Fact]
    public void EmptyToStringSucceeds()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert(string.Empty, typeof(string), out var result));
        Assert.Equal(string.Empty, result);
    }

    //--------------------------------------------------------------------------------
    // Parse
    //--------------------------------------------------------------------------------

    [Theory]
    [InlineData(typeof(byte))]
    [InlineData(typeof(sbyte))]
    [InlineData(typeof(short))]
    [InlineData(typeof(ushort))]
    [InlineData(typeof(int))]
    [InlineData(typeof(uint))]
    [InlineData(typeof(long))]
    [InlineData(typeof(ulong))]
    [InlineData(typeof(char))]
    [InlineData(typeof(double))]
    [InlineData(typeof(float))]
    [InlineData(typeof(decimal))]
    [InlineData(typeof(BigInteger))]
    [InlineData(typeof(bool))]
    [InlineData(typeof(DateTime))]
    [InlineData(typeof(DateTimeOffset))]
    [InlineData(typeof(TimeSpan))]
    [InlineData(typeof(Guid))]
    [InlineData(typeof(Enum1Type))]
    public void InvalidStringFails(Type targetType)
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert("invalid", targetType, out var result));
        Assert.Null(result);
    }

    [Theory]
    [InlineData(typeof(byte?))]
    [InlineData(typeof(sbyte?))]
    [InlineData(typeof(short?))]
    [InlineData(typeof(ushort?))]
    [InlineData(typeof(int?))]
    [InlineData(typeof(uint?))]
    [InlineData(typeof(long?))]
    [InlineData(typeof(ulong?))]
    [InlineData(typeof(char?))]
    [InlineData(typeof(double?))]
    [InlineData(typeof(float?))]
    [InlineData(typeof(decimal?))]
    [InlineData(typeof(BigInteger?))]
    [InlineData(typeof(bool?))]
    [InlineData(typeof(DateTime?))]
    [InlineData(typeof(DateTimeOffset?))]
    [InlineData(typeof(TimeSpan?))]
    [InlineData(typeof(Guid?))]
    [InlineData(typeof(Enum1Type?))]
    public void InvalidStringToNullableFails(Type targetType)
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert("invalid", targetType, out var result));
        Assert.Null(result);
    }

    [Theory]
    [InlineData("1", typeof(byte))]
    [InlineData("-1", typeof(sbyte))]
    [InlineData("-1", typeof(short))]
    [InlineData("1", typeof(ushort))]
    [InlineData("-1", typeof(int))]
    [InlineData("1", typeof(uint))]
    [InlineData("-1", typeof(long))]
    [InlineData("1", typeof(ulong))]
    [InlineData("a", typeof(char))]
    [InlineData("1.5", typeof(double))]
    [InlineData("1.5", typeof(float))]
    [InlineData("1.5", typeof(decimal))]
    [InlineData("1", typeof(BigInteger))]
    [InlineData("True", typeof(bool))]
    [InlineData("2000-01-02", typeof(DateTime))]
    [InlineData("2000-01-02", typeof(DateTimeOffset))]
    [InlineData("01:02:03", typeof(TimeSpan))]
    [InlineData("3f2504e0-4f89-11d3-9a0c-0305e82c3301", typeof(Guid))]
    [InlineData("One", typeof(Enum1Type))]
    [InlineData("1", typeof(int?))]
    [InlineData("True", typeof(bool?))]
    [InlineData("One", typeof(Enum1Type?))]
    public void ValidStringSucceeds(string value, Type targetType)
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert(value, targetType, out var result));
        Assert.NotNull(result);
        Assert.Equal(converter.Convert(value, targetType), result);
    }

    [Fact]
    public void ConvertResultOnFailureIsNotChanged()
    {
        var converter = new ObjectConverter();
        Assert.Equal(0, converter.Convert("invalid", typeof(int)));
        Assert.Null(converter.Convert("invalid", typeof(int?)));
        Assert.False((bool)converter.Convert("invalid", typeof(bool))!);
        Assert.Null(converter.Convert("invalid", typeof(Enum1Type?)));
    }

    //--------------------------------------------------------------------------------
    // Range
    //--------------------------------------------------------------------------------

    [Theory]
    [InlineData(typeof(byte))]
    [InlineData(typeof(sbyte))]
    [InlineData(typeof(short))]
    [InlineData(typeof(ushort))]
    [InlineData(typeof(int))]
    [InlineData(typeof(uint))]
    [InlineData(typeof(long))]
    [InlineData(typeof(ulong))]
    [InlineData(typeof(char))]
    [InlineData(typeof(byte?))]
    [InlineData(typeof(sbyte?))]
    [InlineData(typeof(short?))]
    [InlineData(typeof(ushort?))]
    [InlineData(typeof(int?))]
    [InlineData(typeof(uint?))]
    [InlineData(typeof(long?))]
    [InlineData(typeof(ulong?))]
    [InlineData(typeof(char?))]
    public void DecimalAndBigIntegerOutOfRangeFails(Type targetType)
    {
        var converter = new ObjectConverter();
        foreach (var value in (object[])[Decimal.MaxValue, Decimal.MinValue, new BigInteger(Decimal.MaxValue), new BigInteger(Decimal.MinValue)])
        {
            Assert.False(converter.TryConvert(value, targetType, out var result));
            Assert.Null(result);
        }

        foreach (var value in (object[])[1m, BigInteger.One])
        {
            Assert.True(converter.TryConvert(value, targetType, out var result));
            Assert.Equal(converter.Convert(value, targetType), result);
        }
    }

    [Fact]
    public void FloatingPointToDecimalAndBigIntegerOutOfRangeFails()
    {
        var converter = new ObjectConverter();
        (object, Type)[] outOfRangeValues =
        [
            (1e30, typeof(decimal)),
            (Double.NaN, typeof(decimal?)),
            (1e30f, typeof(decimal)),
            (Single.NaN, typeof(decimal?)),
            (BigInteger.Pow(10, 30), typeof(decimal)),
            (BigInteger.Pow(10, 30), typeof(decimal?)),
            (Double.NaN, typeof(BigInteger)),
            (Double.PositiveInfinity, typeof(BigInteger?)),
            (Single.NaN, typeof(BigInteger)),
            (Single.PositiveInfinity, typeof(BigInteger?))
        ];
        foreach (var (value, targetType) in outOfRangeValues)
        {
            Assert.False(converter.TryConvert(value, targetType, out var result));
            Assert.Null(result);
        }

        (object, Type)[] values =
        [
            (1.5, typeof(decimal)),
            (1.5f, typeof(decimal?)),
            (BigInteger.One, typeof(decimal)),
            (1.5, typeof(BigInteger)),
            (1.5f, typeof(BigInteger?))
        ];
        foreach (var (value, targetType) in values)
        {
            Assert.True(converter.TryConvert(value, targetType, out var result));
            Assert.Equal(converter.Convert(value, targetType), result);
        }
    }

    //--------------------------------------------------------------------------------
    // Element
    //--------------------------------------------------------------------------------

    [Theory]
    [InlineData(typeof(int[]))]
    [InlineData(typeof(IEnumerable<int>))]
    [InlineData(typeof(ICollection<int>))]
    [InlineData(typeof(IList<int>))]
    [InlineData(typeof(List<int>))]
    [InlineData(typeof(ISet<int>))]
    [InlineData(typeof(HashSet<int>))]
    [InlineData(typeof(IReadOnlyCollection<int>))]
    [InlineData(typeof(IReadOnlyList<int>))]
    [InlineData(typeof(ReadOnlyCollection<int>))]
    [InlineData(typeof(LinkedList<int>))]
    [InlineData(typeof(Queue<int>))]
    [InlineData(typeof(Stack<int>))]
    [InlineData(typeof(ObservableCollection<int>))]
    [InlineData(typeof(ReadOnlyObservableCollection<int>))]
    [InlineData(typeof(ConcurrentQueue<int>))]
    [InlineData(typeof(ConcurrentStack<int>))]
    [InlineData(typeof(ConcurrentBag<int>))]
    public void InvalidElementFails(Type targetType)
    {
        var converter = new ObjectConverter();
        foreach (var source in CreateSources("1", "x", "3"))
        {
            Assert.False(converter.TryConvert(source, targetType, out var result));
            Assert.Null(result);
        }

        foreach (var source in CreateSources("1", "2", "3"))
        {
            Assert.True(converter.TryConvert(source, targetType, out var result));
            Assert.Equal([1, 2, 3], ((IEnumerable<int>)result!).Order());
        }
    }

    [Fact]
    public void NullOrEmptyElementFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert((string?[])["1", null], typeof(int[]), out _));
        Assert.False(converter.TryConvert((string[])["1", string.Empty], typeof(List<int>), out _));
        Assert.False(converter.TryConvert((int?[])[1, null], typeof(int[]), out _));
        Assert.False(converter.TryConvert((long[])[1, 300], typeof(byte[]), out _));
        Assert.False(converter.TryConvert((int?[])[1, 300], typeof(byte[]), out _));
        Assert.False(converter.TryConvert((int?[])[1, 300], typeof(byte?[]), out _));
    }

    [Fact]
    public void NullOrEmptyElementToNullableSucceeds()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert((string?[])["1", null, string.Empty], typeof(int?[]), out var result));
        Assert.Equal([1, null, null], Assert.IsType<int?[]>(result));
        Assert.True(converter.TryConvert((int?[])[1, null], typeof(List<long?>), out result));
        Assert.Equal((long?[])[1, null], Assert.IsType<List<long?>>(result));
        Assert.True(converter.TryConvert((int?[])[1, null], typeof(string[]), out result));
        Assert.Equal((string?[])["1", null], Assert.IsType<string[]>(result));
        Assert.True(converter.TryConvert((int?[])[1, 2], typeof(int[]), out result));
        Assert.Equal([1, 2], Assert.IsType<int[]>(result));
    }

    [Fact]
    public void SameElementTypeSucceeds()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert((int[])[1, 2], typeof(List<int>), out var result));
        Assert.Equal([1, 2], Assert.IsType<List<int>>(result));
        Assert.True(converter.TryConvert(new List<int> { 1, 2 }, typeof(int[]), out result));
        Assert.Equal([1, 2], Assert.IsType<int[]>(result));
        Assert.True(converter.TryConvert((int?[])[1, null], typeof(List<int?>), out result));
        Assert.Equal([1, null], Assert.IsType<List<int?>>(result));
    }

    [Fact]
    public void NestedElementFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert((string[][])[["1"], ["2", "x"]], typeof(List<int[]>), out _));
        Assert.True(converter.TryConvert((string[][])[["1"], ["2", "3"]], typeof(List<int[]>), out var result));
        Assert.Equal([[1], [2, 3]], Assert.IsType<List<int[]>>(result));
    }

    [Fact]
    public void SourceExceptionIsThrown()
    {
        var converter = new ObjectConverter();
        Assert.Throws<InvalidOperationException>(() => converter.TryConvert(Throwing(), typeof(int[]), out _));

        static IEnumerable<string> Throwing()
        {
            yield return "1";
            throw new InvalidOperationException();
        }
    }

    [Fact]
    public void ConvertElementResultOnFailureIsNotChanged()
    {
        var converter = new ObjectConverter();
        Assert.Equal([1, 0], Assert.IsType<int[]>(converter.Convert((string[])["1", "x"], typeof(int[]))));
        Assert.Equal((int?[])[1, null], Assert.IsType<List<int?>>(converter.Convert((string[])["1", "x"], typeof(List<int?>))));
    }

    private static IEnumerable<object> CreateSources(params string[] values)
    {
        yield return values;
        yield return new List<string>(values);
        yield return new HashSet<string>(values);
        yield return new Queue<string>(values);
        yield return values.Select(static x => x);
    }

    //--------------------------------------------------------------------------------
    // Constructor
    //--------------------------------------------------------------------------------

    [Fact]
    public void ThrowingConstructorFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert("x", typeof(Version), out var result));
        Assert.Null(result);
        Assert.False(converter.TryConvert(-1, typeof(ConstructorClassType), out result));
        Assert.Null(result);
        Assert.False(converter.TryConvert("-1", typeof(ConstructorClassType), out result));
        Assert.Null(result);
        Assert.False(converter.TryConvert(-1, typeof(ConstructorStructType), out result));
        Assert.Null(result);
    }

    [Fact]
    public void InvalidConstructorParameterFails()
    {
        var converter = new ObjectConverter();
        foreach (var value in (object[])["x", string.Empty, 1e30, 1L + Int32.MaxValue])
        {
            Assert.False(converter.TryConvert(value, typeof(ConstructorClassType), out var result));
            Assert.Null(result);
        }

        Assert.False(converter.TryConvert("x", typeof(ConstructorStructType), out _));
    }

    [Fact]
    public void ConstructorSucceeds()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert("1.2", typeof(Version), out var result));
        Assert.Equal(new Version(1, 2), result);
        foreach (var value in (object[])[1, "1", 1L])
        {
            Assert.True(converter.TryConvert(value, typeof(ConstructorClassType), out result));
            Assert.Equal(1, Assert.IsType<ConstructorClassType>(result).Value);
            Assert.True(converter.TryConvert(value, typeof(ConstructorStructType), out result));
            Assert.Equal(1, Assert.IsType<ConstructorStructType>(result).Value);
        }
    }

    [Fact]
    public void ThrowingConstructorConvertsToDefault()
    {
        var converter = new ObjectConverter();
        Assert.Null(converter.Convert("x", typeof(Version)));
        Assert.Null(converter.Convert(-1, typeof(ConstructorClassType)));
        Assert.Null(converter.Convert("-1", typeof(ConstructorClassType)));
        Assert.Equal(default(ConstructorStructType), converter.Convert(-1, typeof(ConstructorStructType)));
        Assert.Equal(0, Assert.IsType<ConstructorClassType>(converter.Convert("x", typeof(ConstructorClassType))).Value);
        Assert.Null(converter.CreateConverter(typeof(string), typeof(Version))!("x"));
    }

    [Fact]
    public void ThrowingConstructorToNullableConvertsToNull()
    {
        var converter = new ObjectConverter();
        foreach (var value in (object[])[-1, "-1", "x"])
        {
            Assert.Null(converter.Convert(value, typeof(ConstructorStructType?)));
            Assert.False(converter.TryConvert(value, typeof(ConstructorStructType?), out var result));
            Assert.Null(result);
        }

        Assert.Equal(1, Assert.IsType<ConstructorStructType>(converter.Convert("1", typeof(ConstructorStructType?))).Value);
        Assert.True(converter.TryConvert(1, typeof(ConstructorStructType?), out var converted));
        Assert.Equal(1, Assert.IsType<ConstructorStructType>(converted).Value);
        Assert.True(converter.TryConvert(string.Empty, typeof(ConstructorStructType?), out converted));
        Assert.Null(converted);
    }

    [Fact]
    public void EnumToTypeHasMultipleNumericConstructors()
    {
        var converter = new ObjectConverter();
        foreach (var value in (object[])[ByteEnumType.One, UShortEnumType.One, Enum1Type.One, (ULongEnumType)1])
        {
            Assert.Equal(1m, converter.Convert(value, typeof(decimal)));
            Assert.Equal(1m, converter.Convert(value, typeof(decimal?)));
            Assert.Equal(BigInteger.One, converter.Convert(value, typeof(BigInteger)));
            Assert.True(converter.TryConvert(value, typeof(decimal), out var result));
            Assert.Equal(1m, result);
        }
    }

    [Fact]
    public void DiagnosticsCountsBothCaches()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.CanConvert(typeof(string), typeof(int)));
        Assert.Equal(1, converter.Diagnostics.CacheCount);
        Assert.Equal(0, converter.Diagnostics.TryCacheCount);

        Assert.True(converter.TryConvert("1", typeof(int), out _));
        Assert.True(converter.TryConvert("1", typeof(long), out _));
        Assert.Equal(1, converter.Diagnostics.CacheCount);
        Assert.Equal(2, converter.Diagnostics.TryCacheCount);
        Assert.True(converter.Diagnostics.TryCacheDepth > 0);
        Assert.True(converter.Diagnostics.TryCacheWidth > 0);
    }

    [Fact]
    public void CircularConstructorIsIgnored()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.CanConvert(typeof(DateOnly), typeof(CopyConstructorType)));
        Assert.False(converter.TryConvert(new DateOnly(2000, 1, 1), typeof(CopyConstructorType), out _));
        Assert.Equal(1, Assert.IsType<CopyConstructorType>(converter.Convert("1", typeof(CopyConstructorType))).Value);
        Assert.False(converter.CanConvert(typeof(DateOnly), typeof(CircularConstructorType1)));
        Assert.False(converter.TryConvert(new DateOnly(2000, 1, 1), typeof(CircularConstructorType2), out _));
        Assert.Equal(1, Assert.IsType<CircularConstructorType1>(converter.Convert("1", typeof(CircularConstructorType1))).Value);
        Assert.True(converter.TryConvert("1", typeof(CircularConstructorType2), out var result));
        Assert.Equal(1, Assert.IsType<CircularConstructorType2>(result).Value);
    }

    [Fact]
    public void CircularConstructorFailureReturnsFalse()
    {
        foreach (var value in (object[])["x", 1e30, Int64.MaxValue])
        {
            var converter = new ObjectConverter();
            object[] values = [value];
            Assert.False(converter.TryConvert(value, typeof(Point), out _));
            Assert.False(converter.TryConvert(value, typeof(Point?), out _));
            Assert.False(converter.TryConvert(values, typeof(Point[]), out _));
            Assert.Equal(Point.Empty, converter.Convert(value, typeof(Point)));
            Assert.False(converter.TryConvert(value, typeof(Point), out _));
        }

        Assert.True(new ObjectConverter().TryConvert(5L, typeof(Point), out var result));
        Assert.Equal(new Point(5), result);
    }

    [Fact]
    public void CircularCollectionFailureReturnsFalse()
    {
        Assert.False(new ObjectConverter().TryConvert(new NestedEnumerableType(), typeof(NestedCollectionTargetType), out _));
    }

    [Fact]
    public void CircularHolderFailureReturnsFalse()
    {
        Assert.False(new ObjectConverter().TryConvert(new NestedHolderSourceType(), typeof(NestedHolderFailureType), out _));
    }

    [Fact]
    public void CircularConstructorResultDoesNotDependOnOrder()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.CanConvert(typeof(int), typeof(CircularConstructorType3)));
        Assert.True(converter.CanConvert(typeof(int), typeof(CircularConstructorType4)));
        Assert.True(converter.TryConvert(1, typeof(CircularConstructorType3), out var result3));
        Assert.Equal("1", Assert.IsType<CircularConstructorType3>(result3).Value);
        Assert.True(converter.TryConvert(1, typeof(CircularConstructorType4), out var result4));
        Assert.Equal("1", Assert.IsType<CircularConstructorType4>(result4).Value);

        converter.Reset();
        Assert.True(converter.CanConvert(typeof(int), typeof(CircularConstructorType4)));
        Assert.True(converter.CanConvert(typeof(int), typeof(CircularConstructorType3)));
    }

    [Fact]
    public void CircularConstructorThroughCollectionIsIgnored()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.CanConvert(typeof(NestedEnumerableType), typeof(NestedConstructorType)));
        Assert.False(converter.TryConvert(new NestedEnumerableType(), typeof(NestedConstructorType), out _));
    }

    [Fact]
    public void ConstructorWithSpanParameterIsIgnored()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.CanConvert(typeof(object), typeof(decimal)));
        Assert.False(converter.TryConvert(new object(), typeof(decimal), out _));

        int[] values = [1, 2];
        Assert.False(converter.CanConvert(typeof(int[]), typeof(Vector2)));
        Assert.False(converter.TryConvert(values, typeof(Vector2), out _));
    }

    [Fact]
    public void ConstructorWithPointerParameterIsIgnored()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.CanConvert(typeof(nint), typeof(nuint)));
        Assert.False(converter.TryConvert((nint)1, typeof(nuint), out _));
        Assert.False(converter.CanConvert(typeof(DateOnly), typeof(nuint)));
    }

    [Fact]
    public void ByRefLikeTypeIsNotSupported()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.CanConvert(typeof(int[]), typeof(ReadOnlySpan<int>)));
        Assert.False(converter.CanConvert(typeof(string), typeof(ReadOnlySpan<char>)));
        Assert.False(converter.TryConvert("a", typeof(ReadOnlySpan<char>), out _));
        Assert.False(converter.CanConvert(typeof(ReadOnlySpan<int>), typeof(decimal)));
    }

    [Fact]
    public void PointerTypeIsNotSupported()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.CanConvert(typeof(char).MakePointerType(), typeof(ArrayConstructorType)));
        Assert.False(converter.CanConvert(typeof(char).MakePointerType(), typeof(string)));
    }

    [Fact]
    public void AbstractTypeIsNotSupported()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.CanConvert(typeof(int), typeof(AbstractConstructorType)));
        Assert.False(converter.TryConvert(1, typeof(AbstractConstructorType), out _));
    }

    //--------------------------------------------------------------------------------
    // ValueHolder
    //--------------------------------------------------------------------------------

    [Fact]
    public void ValueHolderWithInvalidValueFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert(new NotificationValue<string>("x"), typeof(int), out var result));
        Assert.Null(result);
        Assert.False(converter.TryConvert(new NotificationValue<string>("x"), typeof(int?), out result));
        Assert.Null(result);
        Assert.False(converter.TryConvert(new NotificationValue<string?>(null), typeof(int), out _));
        Assert.True(converter.TryConvert(new NotificationValue<string?>(null), typeof(int?), out result));
        Assert.Null(result);
        Assert.True(converter.TryConvert(new NotificationValue<string>("1"), typeof(int), out result));
        Assert.Equal(1, result);
        Assert.True(converter.TryConvert(new NotificationValue<int>(1), typeof(int), out result));
        Assert.Equal(1, result);
    }

    //--------------------------------------------------------------------------------
    // DBNull
    //--------------------------------------------------------------------------------

    [Fact]
    public void DBNullIsSameAsNull()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert(DBNull.Value, typeof(int), out var result));
        Assert.Null(result);
        Assert.True(converter.TryConvert(DBNull.Value, typeof(int?), out result));
        Assert.Null(result);
        Assert.True(converter.TryConvert(DBNull.Value, typeof(string), out result));
        Assert.Null(result);
        Assert.Equal(0, converter.Convert(DBNull.Value, typeof(int)));
    }

    //--------------------------------------------------------------------------------
    // Other
    //--------------------------------------------------------------------------------

    [Fact]
    public void SameTypeSucceeds()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert(1, typeof(int?), out var result));
        Assert.Equal(1, result);
    }

    [Fact]
    public void SameTypeWithoutFactoriesSucceeds()
    {
        var converter = new ObjectConverter([]);
        Assert.True(converter.TryConvert(1, typeof(int?), out var result));
        Assert.Equal(1, result);
    }

    [Fact]
    public void ConverterWithoutParseSucceeds()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert(1, typeof(long), out var result));
        Assert.Equal(1L, result);
        Assert.True(converter.TryConvert(1, typeof(string), out result));
        Assert.Equal("1", result);
    }

    [Fact]
    public void NoConverterFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert(new object(), typeof(int), out var result));
        Assert.Null(result);
    }

    [Fact]
    public void SetFactoriesClearsCache()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert("1", typeof(int), out _));

        converter.SetFactories([]);

        Assert.False(converter.TryConvert("1", typeof(int), out _));
    }

    [Fact]
    public void ConverterCreatedBeforeSetFactoriesIsNotCached()
    {
        var converter = new ObjectConverter();
        converter.SetFactories([new CallbackConverterFactory(1, () => converter.SetFactories([new CallbackConverterFactory(2, null)]))]);
        Assert.Equal(1, converter.Convert("x", typeof(int)));
        Assert.Equal(2, converter.Convert("x", typeof(int)));

        converter.SetFactories([new CallbackConverterFactory(1, () => converter.SetFactories([new CallbackConverterFactory(2, null)]))]);
        Assert.True(converter.TryConvert("x", typeof(int), out var result));
        Assert.Equal(1, result);
        Assert.True(converter.TryConvert("x", typeof(int), out result));
        Assert.Equal(2, result);
    }

    [Fact]
    public void ConverterCreatedBeforeResetIsNotCached()
    {
        var converter = new ObjectConverter();
        converter.SetFactories([new CallbackConverterFactory(1, converter.Reset)]);
        Assert.Equal(1, converter.Convert("x", typeof(int)));
        Assert.Equal(0, converter.Diagnostics.CacheCount);
        Assert.True(converter.TryConvert("x", typeof(int), out _));
        Assert.Equal(0, converter.Diagnostics.TryCacheCount);
    }

    [Fact]
    public void OperatorSucceeds()
    {
        var converter = new ObjectConverter();
        Assert.True(converter.TryConvert(new ImplicitType { Value = 1 }, typeof(int), out var result));
        Assert.Equal(1, result);
        Assert.True(converter.TryConvert(new ImplicitType { Value = 2 }, typeof(int?), out result));
        Assert.Equal(2, result);
        Assert.True(converter.TryConvert(3, typeof(ExplicitType), out result));
        Assert.Equal(3, Assert.IsType<ExplicitType>(result).Value);
        Assert.True(converter.TryConvert(new InParameterImplicitType { Value = 4 }, typeof(int), out result));
        Assert.Equal(4, result);
    }

    [Fact]
    public void ThrowingOperatorFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert(1L, typeof(ThrowingExplicitType), out var result));
        Assert.Null(result);
    }

    [Fact]
    public void ThrowingOperatorToNullableFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert(1L, typeof(ThrowingExplicitType?), out var result));
        Assert.Null(result);
    }

    [Fact]
    public void ThrowingInParameterOperatorFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert(new ThrowingExplicitType { Value = 1 }, typeof(int), out var result));
        Assert.Null(result);
    }

    [Fact]
    public void ThrowingInParameterOperatorToNullableFails()
    {
        var converter = new ObjectConverter();
        Assert.False(converter.TryConvert(new ThrowingExplicitType { Value = 1 }, typeof(int?), out var result));
        Assert.Null(result);
    }

    //--------------------------------------------------------------------------------
    // Default implementation
    //--------------------------------------------------------------------------------

    [Fact]
    public void DefaultImplementationHandlesNullAndEmpty()
    {
        IObjectConverter converter = new TestObjectConverter();
        Assert.False(converter.TryConvert(null, typeof(int), out _));
        Assert.True(converter.TryConvert(null, typeof(int?), out var result));
        Assert.Null(result);
        Assert.False(converter.TryConvert(string.Empty, typeof(int), out _));
        Assert.True(converter.TryConvert(string.Empty, typeof(int?), out result));
        Assert.Null(result);
    }

    [Fact]
    public void DefaultImplementationUsesConvert()
    {
        IObjectConverter converter = new TestObjectConverter();
        Assert.True(converter.TryConvert("1", typeof(int), out var result));
        Assert.Equal(1, result);
        Assert.False(converter.TryConvert(new object(), typeof(int), out result));
        Assert.Null(result);
    }
}
