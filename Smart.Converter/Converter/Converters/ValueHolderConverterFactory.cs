namespace Smart.Converter.Converters;

using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

using Smart.ComponentModel;

[RequiresDynamicCode("ValueHolderConverterFactory uses MakeGenericType/MakeGenericMethod at runtime.")]
[RequiresUnreferencedCode("ValueHolderConverterFactory uses reflection to discover types at runtime.")]
public sealed class ValueHolderConverterFactory : IConverterFactory
{
    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return CreateConverter(sourceType, targetType, context is ObjectConverter owner ? owner.CreateElementConverter : context.CreateConverter);
    }

    Func<object, object?>? IConverterFactory.GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return context is ObjectConverter objectConverter
            ? CreateConverter(sourceType, targetType, objectConverter.CreateTryConverter)
            : null;
    }

    private static Func<object, object?>? CreateConverter(Type sourceType, Type targetType, Func<Type, Type, Func<object?, object?>?> valueConverterFactory)
    {
        var isSourceValueType = sourceType.IsValueHolderType();
        if (isSourceValueType)
        {
            var property = sourceType.GetValueHolderProperty()!;
            var sourceValueType = property.PropertyType;
            var type = targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType)! : targetType;
            if (sourceValueType == type)
            {
                if (!RuntimeFeature.IsDynamicCodeSupported)
                {
                    var getter = MethodInvoker.Create(property.GetMethod!);
                    return getter.Invoke;
                }

                return ((IConverter)Activator.CreateInstance(typeof(ValueHolderConverter<>).MakeGenericType(sourceValueType))!).Convert;
            }

            var converter = valueConverterFactory(sourceValueType, targetType);
            if (converter != null)
            {
                if (!RuntimeFeature.IsDynamicCodeSupported)
                {
                    var getter = MethodInvoker.Create(property.GetMethod!);
                    return source => converter(getter.Invoke(source));
                }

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
