namespace Smart.Converter;

public sealed class CallbackConverterFactory : IConverterFactory
{
    private readonly int value;

    private readonly Action? callback;

    public CallbackConverterFactory(int value, Action? callback)
    {
        this.value = value;
        this.callback = callback;
    }

    public Func<object, object?> GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        callback?.Invoke();
        return _ => value;
    }
}
