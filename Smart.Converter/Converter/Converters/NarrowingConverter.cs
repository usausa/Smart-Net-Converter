namespace Smart.Converter.Converters;

using System.Numerics;
using System.Runtime.CompilerServices;

internal interface ISourceReader<out T>
{
    static abstract T Read(object source);
}

internal interface INarrowingConverter
{
    Func<object, object?> CreateEnumConverter(Type enumType, object? failureValue);

    Func<object, object?> CreateConverter(bool isNullable);

    Func<object, object?> CreateTryConverter();
}

internal static class NarrowingConverter
{
    public static INarrowingConverter? Find(Type sourceType, Type targetType)
    {
        if (sourceType == typeof(byte))
        {
            return Find<UnboxReader<byte>, byte>(targetType);
        }

        if (sourceType == typeof(sbyte))
        {
            return Find<UnboxReader<sbyte>, sbyte>(targetType);
        }

        if (sourceType == typeof(short))
        {
            return Find<UnboxReader<short>, short>(targetType);
        }

        if (sourceType == typeof(ushort))
        {
            return Find<UnboxReader<ushort>, ushort>(targetType);
        }

        if (sourceType == typeof(int))
        {
            return Find<UnboxReader<int>, int>(targetType);
        }

        if (sourceType == typeof(uint))
        {
            return Find<UnboxReader<uint>, uint>(targetType);
        }

        if (sourceType == typeof(long))
        {
            return targetType == typeof(ulong) ? null : Find<UnboxReader<long>, long>(targetType);
        }

        if (sourceType == typeof(ulong))
        {
            return Find<UnboxReader<ulong>, ulong>(targetType);
        }

        if (sourceType == typeof(char))
        {
            return Find<UnboxReader<char>, char>(targetType);
        }

        if (sourceType == typeof(double))
        {
            return Find<UnboxReader<double>, double>(targetType);
        }

        if (sourceType == typeof(float))
        {
            return Find<UnboxReader<float>, float>(targetType);
        }

        return null;
    }

    public static INarrowingConverter? Find<TReader, TSource>(Type targetType)
        where TReader : struct, ISourceReader<TSource>
        where TSource : struct, INumber<TSource>, IMinMaxValue<TSource>
    {
        if (targetType == typeof(byte))
        {
            return Create<TReader, TSource, byte>();
        }

        if (targetType == typeof(sbyte))
        {
            return Create<TReader, TSource, sbyte>();
        }

        if (targetType == typeof(short))
        {
            return Create<TReader, TSource, short>();
        }

        if (targetType == typeof(ushort))
        {
            return Create<TReader, TSource, ushort>();
        }

        if (targetType == typeof(int))
        {
            return Create<TReader, TSource, int>();
        }

        if (targetType == typeof(uint))
        {
            return Create<TReader, TSource, uint>();
        }

        if (targetType == typeof(long))
        {
            return Create<TReader, TSource, long>();
        }

        if (targetType == typeof(ulong))
        {
            return Create<TReader, TSource, ulong>();
        }

        if (targetType == typeof(char))
        {
            return Create<TReader, TSource, char>();
        }

        return null;
    }

    private static Converter<TReader, TSource, TTarget>? Create<TReader, TSource, TTarget>()
        where TReader : struct, ISourceReader<TSource>
        where TSource : struct, INumber<TSource>, IMinMaxValue<TSource>
        where TTarget : struct, INumber<TTarget>, IMinMaxValue<TTarget>
    {
        return TryCast<TSource, TTarget>(TSource.MinValue, out _) && TryCast<TSource, TTarget>(TSource.MaxValue, out _)
            ? null
            : new Converter<TReader, TSource, TTarget>();
    }

    public static bool TryCast<TSource, TTarget>(TSource value, out TTarget result)
        where TSource : struct, INumber<TSource>, IMinMaxValue<TSource>
        where TTarget : struct, INumber<TTarget>, IMinMaxValue<TTarget>
    {
        result = TTarget.CreateTruncating(value);

        if ((typeof(TSource) == typeof(double)) || (typeof(TSource) == typeof(float)) || (typeof(TSource) == typeof(decimal)))
        {
            var min = TSource.CreateTruncating(TTarget.MinValue);
            return ((value >= min) || (value > min - TSource.One)) && (value < TSource.CreateTruncating(TTarget.MaxValue) + TSource.One);
        }

        return (TSource.CreateTruncating(result) == value) && (TSource.IsNegative(value) == TTarget.IsNegative(result));
    }

    private readonly struct UnboxReader<T> : ISourceReader<T>
        where T : struct
    {
        public static T Read(object source) => (T)source;
    }

    private sealed class Converter<TReader, TSource, TTarget> : INarrowingConverter
        where TReader : struct, ISourceReader<TSource>
        where TSource : struct, INumber<TSource>, IMinMaxValue<TSource>
        where TTarget : struct, INumber<TTarget>, IMinMaxValue<TTarget>
    {
        public Func<object, object?> CreateEnumConverter(Type enumType, object? failureValue)
        {
            return x => TryCast<TSource, TTarget>(TReader.Read(x), out var result) ? ToEnum(enumType, result) : failureValue;
        }

        private static object ToEnum(Type enumType, TTarget value)
        {
            if (typeof(TTarget) == typeof(byte))
            {
                return Enum.ToObject(enumType, Unsafe.BitCast<TTarget, byte>(value));
            }

            if (typeof(TTarget) == typeof(sbyte))
            {
                return Enum.ToObject(enumType, Unsafe.BitCast<TTarget, sbyte>(value));
            }

            if (typeof(TTarget) == typeof(short))
            {
                return Enum.ToObject(enumType, Unsafe.BitCast<TTarget, short>(value));
            }

            if (typeof(TTarget) == typeof(ushort))
            {
                return Enum.ToObject(enumType, Unsafe.BitCast<TTarget, ushort>(value));
            }

            if (typeof(TTarget) == typeof(int))
            {
                return Enum.ToObject(enumType, Unsafe.BitCast<TTarget, int>(value));
            }

            if (typeof(TTarget) == typeof(uint))
            {
                return Enum.ToObject(enumType, Unsafe.BitCast<TTarget, uint>(value));
            }

            if (typeof(TTarget) == typeof(long))
            {
                return Enum.ToObject(enumType, Unsafe.BitCast<TTarget, long>(value));
            }

            if (typeof(TTarget) == typeof(ulong))
            {
                return Enum.ToObject(enumType, Unsafe.BitCast<TTarget, ulong>(value));
            }

            return Enum.ToObject(enumType, value);
        }

        public Func<object, object?> CreateConverter(bool isNullable)
        {
            return isNullable
                ? static x => TryCast<TSource, TTarget>(TReader.Read(x), out var result) ? result : default(TTarget?)
                : static x => TryCast<TSource, TTarget>(TReader.Read(x), out var result) ? result : default;
        }

        public Func<object, object?> CreateTryConverter()
        {
            return static x => TryCast<TSource, TTarget>(TReader.Read(x), out var result) ? result : ConvertFailure.Value;
        }
    }
}
