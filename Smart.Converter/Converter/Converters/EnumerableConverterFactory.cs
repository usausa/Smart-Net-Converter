namespace Smart.Converter.Converters;

using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

[RequiresDynamicCode("EnumerableConverterFactory uses MakeGenericType/MakeGenericMethod at runtime.")]
[RequiresUnreferencedCode("EnumerableConverterFactory uses reflection to discover types at runtime.")]
public sealed partial class EnumerableConverterFactory : IConverterFactory
{
    private const int DefaultStackBufferSize = 64;

    private enum SourceEnumerableType
    {
        Nothing,
        Array,
        Enumerable,
        Collection,
        List,
        Stack
    }

    private interface IEnumerableConverterProvider
    {
        Type GetConverterType(SourceEnumerableType sourceEnumerableType);
    }

    private sealed class ProviderPair
    {
        public IEnumerableConverterProvider SameTypeProvider { get; }

        public IEnumerableConverterProvider OtherTypeProvider { get; }

        public Type CollectionType { get; }

        public ProviderPair(IEnumerableConverterProvider sameTypeProvider, IEnumerableConverterProvider otherTypeProvider, Type collectionType)
        {
            SameTypeProvider = sameTypeProvider;
            OtherTypeProvider = otherTypeProvider;
            CollectionType = collectionType;
        }
    }

    private static readonly Dictionary<Type, ProviderPair> Providers = new()
    {
        { typeof(IEnumerable<>), new ProviderPair(SameTypeListProvider.Default, OtherTypeListProvider.Default, typeof(List<>)) },
        { typeof(ICollection<>), new ProviderPair(SameTypeListProvider.Default, OtherTypeListProvider.Default, typeof(List<>)) },
        { typeof(IList<>), new ProviderPair(SameTypeListProvider.Default, OtherTypeListProvider.Default, typeof(List<>)) },
        { typeof(List<>), new ProviderPair(SameTypeListProvider.Default, OtherTypeListProvider.Default, typeof(List<>)) },
        { typeof(ISet<>), new ProviderPair(SameTypeHashSetProvider.Default, OtherTypeHashSetProvider.Default, typeof(HashSet<>)) },
        { typeof(HashSet<>), new ProviderPair(SameTypeHashSetProvider.Default, OtherTypeHashSetProvider.Default, typeof(HashSet<>)) },
        { typeof(IReadOnlyCollection<>), new ProviderPair(SameTypeReadOnlyCollectionProvider.Default, OtherTypeReadOnlyCollectionProvider.Default, typeof(ReadOnlyCollection<>)) },
        { typeof(IReadOnlyList<>), new ProviderPair(SameTypeReadOnlyCollectionProvider.Default, OtherTypeReadOnlyCollectionProvider.Default, typeof(ReadOnlyCollection<>)) },
        { typeof(ReadOnlyCollection<>), new ProviderPair(SameTypeReadOnlyCollectionProvider.Default, OtherTypeReadOnlyCollectionProvider.Default, typeof(ReadOnlyCollection<>)) },
        { typeof(LinkedList<>), new ProviderPair(SameTypeLinkedListProvider.Default, OtherTypeLinkedListProvider.Default, typeof(LinkedList<>)) },
        { typeof(Queue<>), new ProviderPair(SameTypeQueueProvider.Default, OtherTypeQueueProvider.Default, typeof(Queue<>)) },
        { typeof(Stack<>), new ProviderPair(SameTypeStackProvider.Default, OtherTypeStackProvider.Default, typeof(Stack<>)) },
        { typeof(ObservableCollection<>), new ProviderPair(SameTypeObservableCollectionProvider.Default, OtherTypeObservableCollectionProvider.Default, typeof(ObservableCollection<>)) },
        { typeof(ReadOnlyObservableCollection<>), new ProviderPair(SameTypeReadOnlyObservableCollectionProvider.Default, OtherTypeReadOnlyObservableCollectionProvider.Default, typeof(ReadOnlyObservableCollection<>)) },
        { typeof(ConcurrentQueue<>), new ProviderPair(SameTypeConcurrentQueueProvider.Default, OtherTypeConcurrentQueueProvider.Default, typeof(ConcurrentQueue<>)) },
        { typeof(ConcurrentStack<>), new ProviderPair(SameTypeConcurrentStackProvider.Default, OtherTypeConcurrentStackProvider.Default, typeof(ConcurrentStack<>)) },
        { typeof(ConcurrentBag<>), new ProviderPair(SameTypeConcurrentBagProvider.Default, OtherTypeConcurrentBagProvider.Default, typeof(ConcurrentBag<>)) }
    };

    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return CreateConverter(sourceType, targetType, context is ObjectConverter owner ? owner.CreateElementConverter : context.CreateConverter);
    }

    Func<object, object?>? IConverterFactory.GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        if (context is not ObjectConverter objectConverter)
        {
            return null;
        }

        var useElementConverter = false;
        var converter = CreateConverter(sourceType, targetType, (sourceElementType, targetElementType) =>
        {
            useElementConverter = true;
            return objectConverter.CreateElementTryConverter(sourceElementType, targetElementType);
        });

        return (converter is not null) && useElementConverter ? CreateFailureConverter(converter) : converter;
    }

    private static Func<object, object?> CreateFailureConverter(Func<object, object?> converter)
    {
        return source =>
        {
            try
            {
                return converter(source);
            }
            catch (ConvertFailureException)
            {
                return ConvertFailure.Value;
            }
        };
    }

    private static Func<object, object?>? CreateConverter(Type sourceType, Type targetType, Func<Type, Type, Func<object?, object?>?> elementConverterFactory)
    {
        // To Array
        if (targetType.IsSZArray)
        {
            var targetElementType = targetType.GetElementType()!;
            var sourceElementType = ResolveEnumerableType(sourceType, targetElementType, out var enumerableType);
            if (sourceElementType is not null)
            {
                if (!RuntimeFeature.IsDynamicCodeSupported)
                {
                    return CreateReflectionConverter(sourceElementType, targetElementType, typeof(Array), enumerableType, elementConverterFactory);
                }

                if (sourceElementType == targetElementType)
                {
                    // IE<T> to T[]
                    return ((IConverter)Activator.CreateInstance(
                        SameTypeArrayProvider.Default.GetConverterType(enumerableType).MakeGenericType(targetElementType))!).Convert;
                }

                var converter = elementConverterFactory(sourceElementType, targetElementType);
                if (converter is not null)
                {
                    // IE<T1> to T2[]
                    return ((IConverter)Activator.CreateInstance(
                        OtherTypeArrayProvider.Default.GetConverterType(enumerableType).MakeGenericType(sourceElementType, targetElementType),
                        converter)!).Convert;
                }
            }

            return null;
        }

        // To IE<T>
        if (targetType.IsGenericType &&
            Providers.TryGetValue(targetType.GetGenericTypeDefinition(), out var providerPair))
        {
            var targetElementType = targetType.GenericTypeArguments[0];
            var sourceElementType = ResolveEnumerableType(sourceType, targetElementType, out var enumerableType);
            if (sourceElementType is not null)
            {
                if (!RuntimeFeature.IsDynamicCodeSupported)
                {
                    return CreateReflectionConverter(sourceElementType, targetElementType, providerPair.CollectionType, enumerableType, elementConverterFactory);
                }

                if (sourceElementType == targetElementType)
                {
                    // IE<T> to IE<T>
                    return ((IConverter)Activator.CreateInstance(
                        providerPair.SameTypeProvider.GetConverterType(enumerableType).MakeGenericType(targetElementType))!).Convert;
                }

                var converter = elementConverterFactory(sourceElementType, targetElementType);
                if (converter is not null)
                {
                    // IE<T1> to IE<T2>
                    return ((IConverter)Activator.CreateInstance(
                        providerPair.OtherTypeProvider.GetConverterType(enumerableType).MakeGenericType(sourceElementType, targetElementType),
                        converter)!).Convert;
                }
            }
        }

        return null;
    }

    //--------------------------------------------------------------------------------
    // Helper
    //--------------------------------------------------------------------------------

    private static Type? ResolveEnumerableType(Type type, Type targetElementType, out SourceEnumerableType sourceEnumerableType)
    {
        if ((type == typeof(string)) && (targetElementType != typeof(char)) && (targetElementType != typeof(char?)))
        {
            sourceEnumerableType = SourceEnumerableType.Nothing;
            return null;
        }

        if (type.IsSZArray)
        {
            sourceEnumerableType = SourceEnumerableType.Array;
            return type.GetElementType();
        }

        var interfaceTypes = new List<Type>
        {
            type
        };
        interfaceTypes.AddRange(type.GetInterfaces());

        var interfaceType = interfaceTypes.FirstOrDefault(static t => t.IsGenericType && (t.GetGenericTypeDefinition() == typeof(IList<>)));
        if (interfaceType is not null)
        {
            sourceEnumerableType = SourceEnumerableType.List;
            return interfaceType.GenericTypeArguments[0];
        }

        interfaceType = interfaceTypes.FirstOrDefault(static t => t.IsGenericType && (t.GetGenericTypeDefinition() == typeof(ICollection<>)));
        if (interfaceType is not null)
        {
            sourceEnumerableType = SourceEnumerableType.Collection;
            return interfaceType.GenericTypeArguments[0];
        }

        interfaceType = interfaceTypes.FirstOrDefault(static t => t.IsGenericType && (t.GetGenericTypeDefinition() == typeof(IEnumerable<>)));
        if (interfaceType is not null)
        {
            sourceEnumerableType = IsStackType(type) ? SourceEnumerableType.Stack : SourceEnumerableType.Enumerable;
            return interfaceType.GenericTypeArguments[0];
        }

        sourceEnumerableType = SourceEnumerableType.Nothing;
        return null;
    }

    private static bool IsStackType(Type type)
    {
        for (var baseType = type; baseType is not null; baseType = baseType.BaseType)
        {
            if (baseType.IsGenericType &&
                ((baseType.GetGenericTypeDefinition() == typeof(Stack<>)) || (baseType.GetGenericTypeDefinition() == typeof(ConcurrentStack<>))))
            {
                return true;
            }
        }

        return type.GetInterfaces().Any(static t => t.IsGenericType && (t.GetGenericTypeDefinition() == typeof(IImmutableStack<>)));
    }

    private static partial class Helper
    {
        internal static int GetStackCount<T>(object source) => source is Stack<T> stack ? stack.Count : DefaultStackBufferSize;
    }
}
