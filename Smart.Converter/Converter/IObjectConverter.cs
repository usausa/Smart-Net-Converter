namespace Smart.Converter;

public interface IObjectConverter
{
    bool CanConvert<T>(object? value);

    bool CanConvert(object? value, Type targetType);

    bool CanConvert(Type sourceType, Type targetType);

    T? Convert<T>(object? value);

    object? Convert(object? value, Type targetType);

    bool TryConvert(object? value, Type targetType, out object? result)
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

        // Default implementation can't detect parse failure
        if (!CanConvert(value, targetType))
        {
            result = null;
            return false;
        }

        result = Convert(value, targetType);
        return true;
    }

    Func<object?, object?>? CreateConverter(Type sourceType, Type targetType);
}
