namespace Smart.Converter.Converters;

using System.Collections;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

public sealed partial class EnumerableConverterFactory
{
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(List<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(HashSet<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(ReadOnlyCollection<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(LinkedList<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(Queue<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(Stack<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(ObservableCollection<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(ReadOnlyObservableCollection<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(ConcurrentQueue<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(ConcurrentStack<>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicConstructors, typeof(ConcurrentBag<>))]
    private static Func<object, object?>? CreateReflectionConverter(Type sourceElementType, Type targetElementType, Type collectionType, SourceEnumerableType sourceEnumerableType, Func<Type, Type, Func<object?, object?>?> elementConverterFactory)
    {
        Func<object?, object?>? converter = null;
        if (sourceElementType != targetElementType)
        {
            converter = elementConverterFactory(sourceElementType, targetElementType);
            if (converter is null)
            {
                return null;
            }
        }

        var arrayType = targetElementType.MakeArrayType();
        if (collectionType == typeof(Array))
        {
            return source => CreateArray(source, arrayType, converter, false);
        }

        if (collectionType == typeof(ReadOnlyObservableCollection<>))
        {
            var innerType = typeof(ObservableCollection<>).MakeGenericType(targetElementType);
            var innerFactory = CreateCollectionFactory(innerType, arrayType);
            var factory = CreateCollectionFactory(collectionType.MakeGenericType(targetElementType), innerType);
            return source => factory(innerFactory(converter is null ? source : CreateArray(source, arrayType, converter, false))!);
        }

        var isReverse = (sourceEnumerableType == SourceEnumerableType.Stack) && ((collectionType == typeof(Stack<>)) || (collectionType == typeof(ConcurrentStack<>)));
        var isDirect = (converter is null) && !isReverse && ((collectionType != typeof(ReadOnlyCollection<>)) || (sourceEnumerableType is SourceEnumerableType.Array or SourceEnumerableType.List));
        var collectionFactory = CreateCollectionFactory(collectionType.MakeGenericType(targetElementType), arrayType);
        return source => collectionFactory(isDirect ? source : CreateArray(source, arrayType, converter, isReverse));
    }

    private static Func<object, object?> CreateCollectionFactory(Type collectionType, Type parameterType)
    {
        var ci = collectionType.GetConstructors().First(x => (x.GetParameters() is [var parameter]) && parameter.ParameterType.IsAssignableFrom(parameterType));
        var invoker = ConstructorInvoker.Create(ci);
        return invoker.Invoke;
    }

    private static Array CreateArray(object source, Type arrayType, Func<object?, object?>? converter, bool isReverse)
    {
        var values = new List<object?>();
        foreach (var value in (IEnumerable)source)
        {
            values.Add(converter is null ? value : converter(value));
        }

        if (isReverse)
        {
            values.Reverse();
        }

        var array = Array.CreateInstanceFromArrayType(arrayType, values.Count);
        for (var i = 0; i < values.Count; i++)
        {
            array.SetValue(values[i], i);
        }

        return array;
    }
}
