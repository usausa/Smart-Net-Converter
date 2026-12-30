namespace Smart.Converter.Types;

using System.Collections;

using Smart.ComponentModel;

public sealed class ConstructorClassType
{
    public int Value { get; }

    public ConstructorClassType(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }
}

public sealed class ArrayConstructorType
{
    public IReadOnlyList<uint> Values { get; }

    public ArrayConstructorType(uint[] values)
    {
        Values = values;
    }
}

public sealed class StringOrArrayConstructorType
{
    public string Value { get; }

    public StringOrArrayConstructorType(string value)
    {
        Value = value;
    }

    public StringOrArrayConstructorType(uint[] values)
    {
        Value = $"{values.Length}";
    }
}

public sealed class CopyConstructorType
{
    public int Value { get; }

    public CopyConstructorType(CopyConstructorType source)
    {
        Value = source.Value;
    }

    public CopyConstructorType(int value)
    {
        Value = value;
    }
}

public sealed class CircularConstructorType1
{
    public int Value { get; }

    public CircularConstructorType1(CircularConstructorType2 source)
    {
        Value = source.Value;
    }
}

public sealed class CircularConstructorType2
{
    public int Value { get; }

    public CircularConstructorType2(CircularConstructorType1 source)
    {
        Value = source.Value;
    }

    public CircularConstructorType2(int value)
    {
        Value = value;
    }
}

public sealed class CircularConstructorType3
{
    public string Value { get; }

    public CircularConstructorType3(CircularConstructorType4 source)
    {
        Value = source.Value;
    }

    public CircularConstructorType3(string value)
    {
        Value = value;
    }
}

public sealed class CircularConstructorType4
{
    public string Value { get; }

    public CircularConstructorType4(CircularConstructorType3 source)
    {
        Value = source.Value;
    }

    public CircularConstructorType4(CircularConstructorType4 source)
    {
        Value = source.Value;
    }
}

public sealed class NestedEnumerableType : IEnumerable<NestedEnumerableType>
{
    public IEnumerator<NestedEnumerableType> GetEnumerator() => Enumerable.Empty<NestedEnumerableType>().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public sealed class NestedCollectionFailureType
{
    public NestedCollectionFailureType(NestedEnumerableType source)
    {
        throw new ArgumentException($"Invalid source. count=[{source.Count()}]", nameof(source));
    }
}

public sealed class NestedCollectionTargetType
{
    public int Count { get; }

    public NestedCollectionTargetType(IEnumerable<NestedCollectionTargetType> source)
    {
        Count = source.Count();
    }

    public NestedCollectionTargetType(NestedCollectionFailureType? source)
    {
        Count = source is null ? 0 : 1;
    }
}

public sealed class NestedHolderSourceType : IValueHolder<NestedHolderSourceType>
{
    public NestedHolderSourceType Value { get; set; }

    public NestedHolderSourceType()
    {
        Value = this;
    }
}

public sealed class NestedHolderFailureType
{
    public NestedHolderFailureType(NestedHolderSourceType source)
    {
        throw new ArgumentException($"Invalid source. type=[{source.GetType()}]", nameof(source));
    }
}

public sealed class NestedConstructorType
{
    public int Count { get; }

    public NestedConstructorType(IEnumerable<NestedConstructorType> source)
    {
        Count = source.Count();
    }
}

public readonly record struct ConstructorStructType
{
    public int Value { get; }

    public ConstructorStructType(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }
}

#pragma warning disable CA1012
public abstract class AbstractConstructorType
{
    public int Value { get; }

    // ReSharper disable once PublicConstructorInAbstractClass
    public AbstractConstructorType(int value)
    {
        Value = value;
    }
}
#pragma warning restore CA1012
