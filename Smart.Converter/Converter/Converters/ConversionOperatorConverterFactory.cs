namespace Smart.Converter.Converters;

using System.Diagnostics.CodeAnalysis;
using System.Reflection;

public sealed class ConversionOperatorConverterFactory : IConverterFactory
{
#pragma warning disable IL2026, IL3050
    private static readonly MethodInfo CreateTypedMethod = typeof(ConversionOperatorConverterFactory).GetMethod(nameof(CreateTypedConverter), BindingFlags.NonPublic | BindingFlags.Static)!;
#pragma warning restore IL2026, IL3050

    [RequiresDynamicCode("ConversionOperatorConverterFactory uses MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("ConversionOperatorConverterFactory uses reflection to find conversion operators at runtime.")]
    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        var methodInfo = FindConversionOperator(sourceType, targetType);
        return methodInfo is not null ? BuildConverter(methodInfo, targetType.GetDefaultValue()) : null;
    }

    [RequiresDynamicCode("ConversionOperatorConverterFactory uses MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("ConversionOperatorConverterFactory uses reflection to find conversion operators at runtime.")]
    Func<object, object?>? IConverterFactory.GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        var methodInfo = FindConversionOperator(sourceType, targetType);
        return methodInfo is not null ? BuildConverter(methodInfo, ConvertFailure.Value) : null;
    }

    [RequiresUnreferencedCode("ConversionOperatorConverterFactory uses reflection to find conversion operators at runtime.")]
    private static MethodInfo? FindConversionOperator(Type sourceType, Type targetType)
    {
        var underlyingTargetType = targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType)! : targetType;
        var sourceMethods = GetStaticMethods(sourceType);
        var underlyingTargetMethods = GetStaticMethods(underlyingTargetType);
        var targetMethods = underlyingTargetType != targetType ? GetStaticMethods(targetType) : [];

        return Find("op_Implicit") ?? Find("op_CheckedExplicit", "op_Explicit");

        MethodInfo? Find(params ReadOnlySpan<string> names)
        {
            foreach (var name in names)
            {
                var mi = FindOperator(sourceMethods, underlyingTargetMethods, sourceType, underlyingTargetType, name);
                if (mi is not null)
                {
                    return mi;
                }
            }

            if (underlyingTargetType != targetType)
            {
                foreach (var name in names)
                {
                    var mi = FindOperator(sourceMethods, targetMethods, sourceType, targetType, name);
                    if (mi is not null)
                    {
                        return mi;
                    }
                }
            }

            return null;
        }
    }

    [RequiresUnreferencedCode("ConversionOperatorConverterFactory uses reflection to find conversion operators at runtime.")]
    private static MethodInfo[] GetStaticMethods(Type type) => type.GetMethods(BindingFlags.Public | BindingFlags.Static);

    private static MethodInfo? FindOperator(ReadOnlySpan<MethodInfo> sourceMethods, ReadOnlySpan<MethodInfo> targetMethods, Type sourceType, Type targetType, string name)
    {
        foreach (var mi in sourceMethods)
        {
            if ((mi.Name == name) && (mi.ReturnType == targetType))
            {
                return mi;
            }
        }

        foreach (var mi in targetMethods)
        {
            if ((mi.Name == name) && (mi.GetParameters() is [var parameter]) && IsMatchParameterType(parameter.ParameterType, sourceType))
            {
                return mi;
            }
        }

        return null;
    }

    private static bool IsMatchParameterType(Type parameterType, Type sourceType)
    {
        return parameterType.IsNullableType()
            ? Nullable.GetUnderlyingType(parameterType) == sourceType
            : parameterType == sourceType;
    }

    [RequiresDynamicCode("ConversionOperatorConverterFactory uses MakeGenericMethod at runtime.")]
    private static Func<object, object?> BuildConverter(MethodInfo mi, object? failureValue)
    {
        var parameterType = mi.GetParameters()[0].ParameterType;
        if (parameterType.IsByRef)
        {
            return CreateConverter(mi, failureValue);
        }

#pragma warning disable IL2060
        var method = CreateTypedMethod.MakeGenericMethod(parameterType, mi.ReturnType);
#pragma warning restore IL2060
        return (Func<object, object?>)method.Invoke(null, [mi, failureValue])!;
    }

    private static Func<object, object?> CreateTypedConverter<TSource, TDestination>(MethodInfo mi, object? failureValue)
    {
        var func = mi.CreateDelegate<Func<TSource, TDestination>>();
        return source =>
        {
#pragma warning disable CA1031
            try
            {
                return func((TSource)source);
            }
            catch
            {
                return failureValue;
            }
#pragma warning restore CA1031
        };
    }

    private static Func<object, object?> CreateConverter(MethodInfo mi, object? failureValue)
    {
        var invoker = MethodInvoker.Create(mi);
        return source =>
        {
#pragma warning disable CA1031
            try
            {
                return invoker.Invoke(null, source);
            }
            catch
            {
                return failureValue;
            }
#pragma warning restore CA1031
        };
    }
}
