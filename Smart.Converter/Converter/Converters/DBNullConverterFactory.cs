namespace Smart.Converter.Converters;

public sealed class DBNullConverterFactory : IConverterFactory
{
    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        if (sourceType == typeof(DBNull))
        {
            var defaultValue = targetType.GetDefaultValue();
            return _ => defaultValue;
        }

        return null;
    }

    Func<object, object?>? IConverterFactory.GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        if ((sourceType == typeof(DBNull)) && targetType.IsValueType && !targetType.IsNullableType())
        {
            return static _ => ConvertFailure.Value;
        }

        return null;
    }
}
