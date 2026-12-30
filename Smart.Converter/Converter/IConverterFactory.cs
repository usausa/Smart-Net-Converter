namespace Smart.Converter;

public interface IConverterFactory
{
    Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType);

    Func<object, object?>? GetTryConverter(IObjectConverter context, Type sourceType, Type targetType) => null;
}
