namespace Smart.Converter.Converters;

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;

public sealed class ParsableConverterFactory : IConverterFactory
{
#pragma warning disable IL2026, IL3050
    private static readonly MethodInfo CreateMethod = typeof(ParsableConverterFactory).GetMethod(nameof(CreateTypedConverter), BindingFlags.NonPublic | BindingFlags.Static)!;
#pragma warning restore IL2026, IL3050

    private static readonly Dictionary<Type, Func<object?, Func<object, object?>>> Creators = new()
    {
        { typeof(Half), CreateTypedConverter<Half> },
        { typeof(Int128), CreateTypedConverter<Int128> },
        { typeof(UInt128), CreateTypedConverter<UInt128> },
        { typeof(Complex), CreateTypedConverter<Complex> },
        { typeof(IPNetwork), CreateTypedConverter<IPNetwork> }
    };

    [RequiresDynamicCode("ParsableConverterFactory uses MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("ParsableConverterFactory uses reflection to find parsable types at runtime.")]
    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return CreateConverter(sourceType, targetType, static x => x.GetDefaultValue());
    }

    [RequiresDynamicCode("ParsableConverterFactory uses MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("ParsableConverterFactory uses reflection to find parsable types at runtime.")]
    Func<object, object?>? IConverterFactory.GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return CreateConverter(sourceType, targetType, static _ => ConvertFailure.Value);
    }

    [RequiresDynamicCode("ParsableConverterFactory uses MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("ParsableConverterFactory uses reflection to find parsable types at runtime.")]
    private static Func<object, object?>? CreateConverter(Type sourceType, Type targetType, Func<Type, object?> failureValueFactory)
    {
        if (sourceType != typeof(string))
        {
            return null;
        }

        var underlyingTargetType = targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType)! : targetType;
        if (Creators.TryGetValue(underlyingTargetType, out var creator))
        {
            return creator(failureValueFactory(targetType));
        }

        if (!IsParsableType(underlyingTargetType))
        {
            return null;
        }

        try
        {
            return (Func<object, object?>)CreateMethod.MakeGenericMethod(underlyingTargetType).Invoke(null, [failureValueFactory(targetType)])!;
        }
        catch (NotSupportedException) when (!RuntimeFeature.IsDynamicCodeSupported)
        {
            return null;
        }
    }

    [RequiresUnreferencedCode("ParsableConverterFactory uses reflection to find parsable types at runtime.")]
    private static bool IsParsableType(Type type) =>
        type.GetInterfaces().Any(x => x.IsGenericType && (x.GetGenericTypeDefinition() == typeof(IParsable<>)) && (x.GenericTypeArguments[0] == type));

    private static Func<object, object?> CreateTypedConverter<T>(object? failureValue)
        where T : IParsable<T>
    {
        return source =>
        {
#pragma warning disable CA1031
            try
            {
                return T.TryParse((string)source, CultureInfo.InvariantCulture, out var result) ? result : failureValue;
            }
            catch
            {
                return failureValue;
            }
#pragma warning restore CA1031
        };
    }
}
