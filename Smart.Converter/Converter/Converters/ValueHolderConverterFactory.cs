namespace Smart.Converter.Converters;

using System.Diagnostics.CodeAnalysis;

using Smart.ComponentModel;

public sealed class ValueHolderConverterFactory : IConverterFactory
{
    [RequiresDynamicCode("ValueHolderConverterFactory uses MakeGenericType at runtime.")]
    [RequiresUnreferencedCode("ValueHolderConverterFactory uses reflection on ValueHolder types at runtime.")]
    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return CreateConverter(sourceType, targetType, context.CreateConverter);
    }

    [RequiresDynamicCode("ValueHolderConverterFactory uses MakeGenericType at runtime.")]
    [RequiresUnreferencedCode("ValueHolderConverterFactory uses reflection on ValueHolder types at runtime.")]
    Func<object, object?>? IConverterFactory.GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return context is ObjectConverter objectConverter
            ? CreateConverter(sourceType, targetType, objectConverter.CreateTryConverter)
            : null;
    }

    [RequiresDynamicCode("ValueHolderConverterFactory uses MakeGenericType at runtime.")]
    [RequiresUnreferencedCode("ValueHolderConverterFactory uses reflection on ValueHolder types at runtime.")]
    private static Func<object, object?>? CreateConverter(Type sourceType, Type targetType, Func<Type, Type, Func<object?, object?>?> valueConverterFactory)
    {
        var isSourceValueType = sourceType.IsValueHolderType();
        if (isSourceValueType)
        {
            var sourceValueType = sourceType.GetValueHolderProperty()!.PropertyType;
            var type = targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType)! : targetType;
            if (sourceValueType == type)
            {
                return ((IConverter)Activator.CreateInstance(typeof(ValueHolderConverter<>).MakeGenericType(sourceValueType))!).Convert;
            }

            var converter = valueConverterFactory(sourceValueType, targetType);
            if (converter != null)
            {
                return ((IConverter)Activator.CreateInstance(typeof(ValueHolderWithConvertConverter<>).MakeGenericType(sourceValueType), converter)!).Convert;
            }
        }

        return null;
    }

#pragma warning disable CA1812
    private sealed class ValueHolderConverter<T> : IConverter
    {
        public object? Convert(object source)
        {
            return ((IValueHolder<T>)source).Value;
        }
    }
#pragma warning restore CA1812

#pragma warning disable CA1812
    private sealed class ValueHolderWithConvertConverter<T> : IConverter
    {
        private readonly Func<object, object?> converter;

        public ValueHolderWithConvertConverter(Func<object, object?> converter)
        {
            this.converter = converter;
        }

        public object? Convert(object source)
        {
            object? value = ((IValueHolder<T>)source).Value;
            return converter(value!);
        }
    }
#pragma warning restore CA1812
}
