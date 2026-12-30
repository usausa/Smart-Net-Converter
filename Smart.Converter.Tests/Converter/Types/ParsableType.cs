namespace Smart.Converter.Types;

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

public readonly record struct ParsableStructType(int Value) : IParsable<ParsableStructType>
{
    public static ParsableStructType Parse(string s, IFormatProvider? provider) => new(Int32.Parse(s, provider));

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out ParsableStructType result)
    {
        var ret = Int32.TryParse(s, provider, out var value);
        result = new ParsableStructType(value);
        return ret;
    }
}

public sealed class ParsableClassType : IParsable<ParsableClassType>
{
    public string Value { get; }

    public CultureInfo? Culture { get; private init; }

    public ParsableClassType(string value)
    {
        Value = value;
    }

    public static ParsableClassType Parse(string s, IFormatProvider? provider) =>
        TryParse(s, provider, out var result) ? result : throw new FormatException();

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out ParsableClassType result)
    {
        result = Int32.TryParse(s, provider, out _) ? new ParsableClassType(s) { Culture = provider as CultureInfo } : null;
        return result is not null;
    }
}

public readonly record struct ThrowingParsableType : IParsable<ThrowingParsableType>
{
    public static ThrowingParsableType Parse(string s, IFormatProvider? provider) => throw new InvalidOperationException();

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out ThrowingParsableType result) => throw new InvalidOperationException();
}
