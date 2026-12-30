namespace Smart.Converter.AotTests;

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

using Smart.ComponentModel;

internal enum Rank
{
    Low,
    High
}

internal sealed class Holder<T> : IValueHolder<T>
{
    public T Value { get; set; } = default!;
}

internal readonly record struct Distance(long Value);

internal readonly record struct Weight
{
    public int Value { get; private init; }

    public static implicit operator Weight(int value) => new() { Value = value };

    public static implicit operator int(Weight value) => value.Value;
}

internal readonly record struct Code(int Value) : IParsable<Code>
{
    public static Code Parse(string s, IFormatProvider? provider) => new(Int32.Parse(s, provider));

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Code result)
    {
        var parsed = Int32.TryParse(s, NumberStyles.Integer, provider, out var value);
        result = new Code(value);
        return parsed;
    }
}

internal readonly record struct Money(decimal Value)
{
    public static Money Parse(string value) => new(Decimal.Parse(value, CultureInfo.InvariantCulture));
}

internal static class Converters
{
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(Distance))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(Weight))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(Code))]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The members of the types converted in this project are kept by DynamicDependency.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "The reflection path without dynamic code is the target of this project.")]
    public static ObjectConverter GetDefault() => ObjectConverter.Default;
}
