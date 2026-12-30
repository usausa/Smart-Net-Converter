namespace Smart.Converter.Converters;

public sealed class DelegateConverterFactory<TSource, TTarget> : IConverterFactory
    where TSource : notnull
{
    private readonly Func<TSource, TTarget> converter;

    public DelegateConverterFactory(Func<TSource, TTarget> converter)
    {
        this.converter = converter;
    }

    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return IsMatch(sourceType, targetType) ? CreateConverter(targetType.GetDefaultValue()) : null;
    }

    public Func<object, object?>? GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return IsMatch(sourceType, targetType) ? CreateConverter(ConvertFailure.Value) : null;
    }

    private static bool IsMatch(Type sourceType, Type targetType)
    {
        return ((targetType == typeof(TTarget)) || (Nullable.GetUnderlyingType(targetType) == typeof(TTarget))) &&
            typeof(TSource).IsAssignableFrom(sourceType) &&
            !AssignableConverterFactory.IsReinterpretedArray(sourceType, typeof(TSource));
    }

    private Func<object, object?> CreateConverter(object? failureValue)
    {
        return source =>
        {
#pragma warning disable CA1031
            try
            {
                return converter((TSource)source);
            }
            catch
            {
                return failureValue;
            }
#pragma warning restore CA1031
        };
    }
}
