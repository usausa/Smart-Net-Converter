namespace Smart.Converter;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

using Smart.Converter.Converters;

#pragma warning disable CA1034
public sealed class ObjectConverter : IObjectConverter
{
    private sealed class ConverterCache
    {
        public TypePairHashArray Converter { get; } = new();

        public TypePairHashArray TryConverter { get; } = new();
    }

    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Default instance is created intentionally with reflection-based factories.")]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Default instance is created intentionally with reflection-based factories.")]
    public static ObjectConverter Default { get; } = new();

    private static readonly Func<object, object?> IdentityConverter = static x => x;

    [ThreadStatic]
    private static List<(TypePairHashArray Cache, Type SourceType, Type TargetType)>? resolvingPairs;

    [ThreadStatic]
    private static int circularIndex;

    private volatile ConverterCache caches = new();

    private IConverterFactory[] factories;

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public ObjectConverter()
    {
        factories = DefaultObjectFactories.Create();
    }

    public ObjectConverter(IEnumerable<IConverterFactory> converterFactories)
    {
        factories = converterFactories.ToArray();
    }

    public void SetFactories(IEnumerable<IConverterFactory> converterFactories)
    {
        factories = converterFactories.ToArray();
        caches = new ConverterCache();
    }

    //--------------------------------------------------------------------------------
    // Converter
    //--------------------------------------------------------------------------------

    public void Reset()
    {
        caches = new ConverterCache();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    private Func<object, object?>? FindConverter(Type sourceType, Type targetType)
    {
        if (IsUnderlyingType(sourceType, targetType))
        {
            return IdentityConverter;
        }

        var factoriesLocal = factories;
        // ReSharper disable once ForCanBeConvertedToForeach
        for (var i = 0; i < factoriesLocal.Length; i++)
        {
            var converter = factoriesLocal[i].GetConverter(this, sourceType, targetType);
            if (converter is not null)
            {
                return converter;
            }
        }

        return null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    private Func<object, object?>? GetConverter(Type sourceType, Type targetType)
    {
        var cache = caches.Converter;
        if (!cache.TryGetValue(sourceType, targetType, out var converter))
        {
            converter = ResolveConverter(cache, sourceType, targetType, FindConverter);
        }

        return converter;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    private Func<object, object?>? FindTryConverter(Type sourceType, Type targetType)
    {
        if (IsUnderlyingType(sourceType, targetType))
        {
            return IdentityConverter;
        }

        var factoriesLocal = factories;
        // ReSharper disable once ForCanBeConvertedToForeach
        for (var i = 0; i < factoriesLocal.Length; i++)
        {
            var factory = factoriesLocal[i];
            var converter = factory.GetTryConverter(this, sourceType, targetType);
            if ((converter is null) && (factory is not (ConstructorConverterFactory or EnumerableConverterFactory or ValueHolderConverterFactory)))
            {
                converter = factory.GetConverter(this, sourceType, targetType);
            }

            if (converter is not null)
            {
                return converter;
            }
        }

        return null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    private Func<object, object?>? GetTryConverter(Type sourceType, Type targetType)
    {
        var cache = caches.TryConverter;
        if (!cache.TryGetValue(sourceType, targetType, out var converter))
        {
            converter = ResolveConverter(cache, sourceType, targetType, FindTryConverter);
        }

        return converter;
    }

    private static Func<object, object?>? ResolveConverter(TypePairHashArray cache, Type sourceType, Type targetType, Func<Type, Type, Func<object, object?>?> finder)
    {
        if (sourceType.IsByRefLike || sourceType.IsPointer || targetType.IsByRefLike)
        {
            return null;
        }

        var pairs = resolvingPairs ??= [];
        var pair = (cache, sourceType, targetType);
        var index = pairs.IndexOf(pair);
        if (index >= 0)
        {
            circularIndex = Math.Min(circularIndex, index);
            return null;
        }

        Func<object, object?>? converter;
        pairs.Add(pair);
        try
        {
            converter = finder(sourceType, targetType);
        }
        finally
        {
            pairs.RemoveAt(pairs.Count - 1);
        }

        if (circularIndex >= pairs.Count)
        {
            circularIndex = Int32.MaxValue;
        }
        else if (converter is null)
        {
            return null;
        }

        return cache.AddIfNotExist(sourceType, targetType, (_, _) => converter);
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public bool CanConvert<T>(object? value)
    {
        return CanConvert(value, typeof(T));
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public bool CanConvert(object? value, Type targetType)
    {
        if (value is null)
        {
            return true;
        }

        var sourceType = value.GetType();
        if (sourceType == targetType)
        {
            return true;
        }

        return GetConverter(sourceType, targetType) is not null;
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public bool CanConvert(Type sourceType, Type targetType)
    {
        return GetConverter(sourceType.IsNullableType() ? Nullable.GetUnderlyingType(sourceType)! : sourceType, targetType) is not null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public T? Convert<T>(object? value)
    {
        return (T?)Convert(value, typeof(T));
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public object? Convert(object? value, Type targetType)
    {
        // Specialized null
        if (value is null)
        {
            return targetType.GetDefaultValue();
        }

        // Specialized same type for performance (Nullable is excluded because operation is slow)
        var sourceType = value.GetType();
        if (sourceType == targetType)
        {
            return value;
        }

        var converter = GetConverter(sourceType, targetType);
        if (converter is null)
        {
            throw new ObjectConverterException($"Type {sourceType} can't convert to {targetType}");
        }

        return converter(value);
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public bool TryConvert(object? value, Type targetType, out object? result)
    {
        // Specialized null
        if (value is null)
        {
            result = null;
            return !targetType.IsValueType || targetType.IsNullableType();
        }

        // Specialized empty string for value type
        if ((value is string { Length: 0 }) && targetType.IsValueType)
        {
            result = null;
            return targetType.IsNullableType();
        }

        // Specialized same type for performance (Nullable is excluded because operation is slow)
        var sourceType = value.GetType();
        if (sourceType == targetType)
        {
            result = value;
            return true;
        }

        var converter = GetTryConverter(sourceType, targetType);
        if (converter is null)
        {
            result = null;
            return false;
        }

        var converted = converter(value);
        if (converted == ConvertFailure.Value)
        {
            result = null;
            return false;
        }

        result = converted;
        return true;
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public Func<object?, object?>? CreateConverter(Type sourceType, Type targetType)
    {
        var converter = GetConverter(sourceType.IsNullableType() ? Nullable.GetUnderlyingType(sourceType)! : sourceType, targetType);
        if (converter is null)
        {
            return null;
        }

        return CreateConverter(
            targetType.GetDefaultValue(),
            targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType)! : targetType,
            converter);
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    internal Func<object?, object?>? CreateTryConverter(Type sourceType, Type targetType)
    {
        var converter = ResolveTryConverter(sourceType, targetType, out var valueType, out var nullValue);
        if (converter is null)
        {
            return null;
        }

        return value => ConvertValue(value, valueType, nullValue, converter);
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    internal Func<object?, object?>? CreateElementTryConverter(Type sourceType, Type targetType)
    {
        var converter = ResolveTryConverter(sourceType, targetType, out var valueType, out var nullValue);
        if (converter is null)
        {
            return null;
        }

        return value =>
        {
            var result = ConvertValue(value, valueType, nullValue, converter);
            return result == ConvertFailure.Value ? throw new ConvertFailureException() : result;
        };
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    private Func<object, object?>? ResolveTryConverter(Type sourceType, Type targetType, out Type valueType, out object? nullValue)
    {
        var isNullable = targetType.IsNullableType();
        valueType = isNullable ? Nullable.GetUnderlyingType(targetType)! : targetType;
        nullValue = targetType.IsValueType && !isNullable ? ConvertFailure.Value : null;
        return GetTryConverter(sourceType.IsNullableType() ? Nullable.GetUnderlyingType(sourceType)! : sourceType, targetType);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static object? ConvertValue(object? value, Type valueType, object? nullValue, Func<object, object?> converter)
    {
        if ((value is null) || ((value is string { Length: 0 }) && valueType.IsValueType))
        {
            return nullValue;
        }

        return value.GetType() == valueType ? value : converter(value);
    }

    private static bool IsUnderlyingType(Type sourceType, Type targetType) =>
        targetType.IsNullableType() && (Nullable.GetUnderlyingType(targetType) == sourceType);

    private static Func<object?, object?> CreateConverter(object? defaultValue, Type targetType, Func<object, object?> converter)
    {
        return value => value is null
            ? defaultValue
            : value.GetType() == targetType
                ? value
                : converter(value);
    }

    //--------------------------------------------------------------------------------
    // Diagnostics
    //--------------------------------------------------------------------------------

    public sealed class DiagnosticsInfo
    {
        public int CacheCount { get; }

        public int CacheWidth { get; }

        public int CacheDepth { get; }

        public int TryCacheCount { get; }

        public int TryCacheWidth { get; }

        public int TryCacheDepth { get; }

        public DiagnosticsInfo(
            int cacheCount,
            int cacheWidth,
            int cacheDepth,
            int tryCacheCount,
            int tryCacheWidth,
            int tryCacheDepth)
        {
            CacheCount = cacheCount;
            CacheWidth = cacheWidth;
            CacheDepth = cacheDepth;
            TryCacheCount = tryCacheCount;
            TryCacheWidth = tryCacheWidth;
            TryCacheDepth = tryCacheDepth;
        }
    }

    public DiagnosticsInfo Diagnostics
    {
        get
        {
            var currentCaches = caches;
            var cacheDiagnostics = currentCaches.Converter.Diagnostics;
            var tryCacheDiagnostics = currentCaches.TryConverter.Diagnostics;
            return new DiagnosticsInfo(
                cacheDiagnostics.Count,
                cacheDiagnostics.Width,
                cacheDiagnostics.Depth,
                tryCacheDiagnostics.Count,
                tryCacheDiagnostics.Width,
                tryCacheDiagnostics.Depth);
        }
    }
}
#pragma warning restore CA1034
