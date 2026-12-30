namespace Smart.Converter.Converters;

internal sealed class ConvertFailureException : InvalidOperationException
{
    public ConvertFailureException()
        : base("Convert failed.")
    {
    }
}
