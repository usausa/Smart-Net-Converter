namespace Smart.Converter.Types;

#pragma warning disable CA1815
#pragma warning disable CA2225
public readonly struct ExplicitType
{
    public int Value { get; init; }

    public static explicit operator int(ExplicitType value) => value.Value;

    public static explicit operator ExplicitType(int value) => new() { Value = value };
}
#pragma warning restore CA2225
#pragma warning restore CA1815

#pragma warning disable CA1815
#pragma warning disable CA2225
public readonly struct NullableExplicitType
{
    public int? Value { get; init; }

    public static explicit operator int?(NullableExplicitType value) => value.Value;

    public static explicit operator NullableExplicitType(int? value) => new() { Value = value };
}
#pragma warning restore CA2225
#pragma warning restore CA1815

#pragma warning disable CA1815
#pragma warning disable CA2225
public readonly struct ThrowingExplicitType
{
    public int Value { get; init; }

    public static explicit operator ThrowingExplicitType(long value) => throw new InvalidOperationException();

    public static explicit operator int(in ThrowingExplicitType value) => throw new InvalidOperationException();
}
#pragma warning restore CA2225
#pragma warning restore CA1815

#pragma warning disable CA1815
#pragma warning disable CA2225
public readonly struct MixedOperatorType
{
    public int Value { get; init; }

    public static explicit operator int(MixedOperatorType value) => value.Value + 1;

    public static explicit operator checked int(MixedOperatorType value) => value.Value + 2;

    public static explicit operator int?(MixedOperatorType value) => value.Value + 3;

    public static implicit operator long?(MixedOperatorType value) => value.Value + 4;

    public static explicit operator long(MixedOperatorType value) => value.Value + 5;
}
#pragma warning restore CA2225
#pragma warning restore CA1815
