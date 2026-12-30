namespace Smart.Converter.Converters;

using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

using Smart.Reflection;

[RequiresDynamicCode("ConstructorConverterFactory uses MakeGenericType/MakeGenericMethod at runtime.")]
[RequiresUnreferencedCode("ConstructorConverterFactory uses reflection to discover types at runtime.")]
public sealed class ConstructorConverterFactory : IConverterFactory
{
    private static readonly MethodInfo CreateMethod = typeof(ConstructorConverterFactory).GetMethod(nameof(CreateTypedConverter), BindingFlags.NonPublic | BindingFlags.Static)!;

    private static readonly MethodInfo CreateWithConvertMethod = typeof(ConstructorConverterFactory).GetMethod(nameof(CreateTypedConverterWithConvert), BindingFlags.NonPublic | BindingFlags.Static)!;

    private readonly IDelegateFactory delegateFactory;

    public ConstructorConverterFactory()
        : this(DelegateFactory.Default)
    {
    }

    public ConstructorConverterFactory(IDelegateFactory delegateFactory)
    {
        this.delegateFactory = delegateFactory;
    }

    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return targetType.IsNullableType() && (context is ObjectConverter objectConverter)
            ? CreateConverter(sourceType, targetType, objectConverter.CreateTryConverter, static _ => null)
            : CreateConverter(sourceType, targetType, context is ObjectConverter owner ? owner.CreateElementConverter : context.CreateConverter, static x => x.GetDefaultValue());
    }

    Func<object, object?>? IConverterFactory.GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return context is ObjectConverter objectConverter
            ? CreateConverter(sourceType, targetType, objectConverter.CreateTryConverter, static _ => ConvertFailure.Value)
            : null;
    }

    private Func<object, object?>? CreateConverter(Type sourceType, Type targetType, Func<Type, Type, Func<object?, object?>?> parameterConverterFactory, Func<Type, object?> failureValueFactory)
    {
        if (targetType.IsAbstract)
        {
            return null;
        }

        var isCollection = targetType.IsAssignableTo(typeof(IEnumerable));
        var ci = FindConstructor(sourceType, targetType);
        var isReinterpreted = (ci is not null) && AssignableConverterFactory.IsReinterpretedArray(sourceType, ci.GetParameters()[0].ParameterType);
        if ((ci is not null) && !isReinterpreted && !(isCollection && IsCapacityConstructor(ci)))
        {
            if (!RuntimeFeature.IsDynamicCodeSupported)
            {
                return CreateInvokerConverter(ci, null, failureValueFactory(targetType));
            }

            var method = CreateMethod.MakeGenericMethod(sourceType, targetType);
            return (Func<object, object?>)method.Invoke(null, [delegateFactory, failureValueFactory(targetType)])!;
        }

        var constructors = targetType.GetConstructors()
            .Where(x => (x.GetParameters().Length == 1) && !x.GetParameters()[0].ParameterType.IsPointer && !(isCollection && IsCapacityConstructor(x)));
        if (isReinterpreted)
        {
            constructors = constructors.Prepend(ci!);
        }

        var pair = constructors
            .Select(x => new
            {
                Constructor = x,
                Converter = parameterConverterFactory(sourceType, x.GetParameters()[0].ParameterType)
            })
            .FirstOrDefault(static x => x.Converter is not null);
        if (pair is not null)
        {
            if (!RuntimeFeature.IsDynamicCodeSupported)
            {
                return CreateInvokerConverter(pair.Constructor, pair.Converter, failureValueFactory(targetType));
            }

            var method = CreateWithConvertMethod.MakeGenericMethod(pair.Constructor.GetParameters()[0].ParameterType, targetType);
            return (Func<object, object?>)method.Invoke(null, [delegateFactory, pair.Converter, failureValueFactory(targetType)])!;
        }

        return null;
    }

    private static ConstructorInfo? FindConstructor(Type sourceType, Type targetType)
    {
        try
        {
            return targetType.GetConstructor([sourceType]);
        }
        catch (AmbiguousMatchException)
        {
            return null;
        }
    }

    private static bool IsCapacityConstructor(ConstructorInfo ci) => ci.GetParameters()[0].ParameterType == typeof(int);

    private static Func<object, object?> CreateInvokerConverter(ConstructorInfo ci, Func<object, object?>? converter, object? failureValue)
    {
        var invoker = ConstructorInvoker.Create(ci);
        return x =>
        {
            var parameter = converter is null ? x : converter(x);
            if (parameter == ConvertFailure.Value)
            {
                return failureValue;
            }

#pragma warning disable CA1031
            try
            {
                return invoker.Invoke(parameter);
            }
            catch
            {
                return failureValue;
            }
#pragma warning restore CA1031
        };
    }

    private static Func<object, object?> CreateTypedConverter<TParameter, TTarget>(IDelegateFactory delegateFactory, object? failureValue)
    {
        var factory = delegateFactory.CreateFactory<TParameter, TTarget>();
        return x =>
        {
#pragma warning disable CA1031
            try
            {
                return factory((TParameter)x);
            }
            catch
            {
                return failureValue;
            }
#pragma warning restore CA1031
        };
    }

    private static Func<object, object?> CreateTypedConverterWithConvert<TParameter, TTarget>(IDelegateFactory delegateFactory, Func<object, object?> converter, object? failureValue)
    {
        var factory = delegateFactory.CreateFactory<TParameter, TTarget>();
        return x =>
        {
            var parameter = converter(x);
            if (parameter == ConvertFailure.Value)
            {
                return failureValue;
            }

#pragma warning disable CA1031
            try
            {
                return factory((TParameter)parameter!);
            }
            catch
            {
                return failureValue;
            }
#pragma warning restore CA1031
        };
    }
}
