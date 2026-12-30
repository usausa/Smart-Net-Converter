namespace Smart.Converter.Converters;

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

public sealed class ToStringConverterFactory : IConverterFactory
{
    private static readonly Func<object, object?> RoundTripConverter = static x => ((IFormattable)x).ToString("O", CultureInfo.InvariantCulture);

    private static readonly Func<object, object?> Converter = static x => x is IFormattable formattable
        ? formattable.ToString(null, CultureInfo.InvariantCulture)
        : x.ToString();

    private static readonly Func<object, object?> ObjectConverter = static x => x is DateTime or DateTimeOffset or DateOnly or TimeOnly
        ? RoundTripConverter(x)
        : Converter(x);

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        if (targetType != typeof(string))
        {
            return null;
        }

        if ((sourceType == typeof(DateOnly)) || (sourceType == typeof(TimeOnly)))
        {
            return RoundTripConverter;
        }

        return sourceType.IsSealed ? Converter : ObjectConverter;
    }
}
