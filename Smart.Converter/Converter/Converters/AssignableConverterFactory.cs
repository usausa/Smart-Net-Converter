namespace Smart.Converter.Converters;

using System.Diagnostics.CodeAnalysis;

public sealed class AssignableConverterFactory : IConverterFactory
{
    private static readonly Func<object, object> Converter = static x => x;

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return targetType.IsAssignableFrom(sourceType) && !IsReinterpretedArray(sourceType, targetType) ? Converter : null;
    }

    internal static bool IsReinterpretedArray(Type sourceType, Type targetType)
    {
        if (!sourceType.IsArray)
        {
            return false;
        }

        var targetElementType = targetType.IsArray
            ? targetType.GetElementType()!
            : targetType.IsGenericType ? targetType.GenericTypeArguments[0] : null;
        if (targetElementType is null)
        {
            return false;
        }

        var sourceElementType = sourceType.GetElementType()!;
        return targetElementType.IsValueType
            ? GetUnderlyingType(sourceElementType) != GetUnderlyingType(targetElementType)
            : IsReinterpretedArray(sourceElementType, targetElementType);
    }

    private static Type GetUnderlyingType(Type type) => type.IsEnum ? Enum.GetUnderlyingType(type) : type;
}
