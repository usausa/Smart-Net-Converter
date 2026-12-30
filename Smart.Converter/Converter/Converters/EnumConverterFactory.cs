namespace Smart.Converter.Converters;

using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

public sealed class EnumConverterFactory : IConverterFactory
{
    private static readonly HashSet<Type> UnderlyingTypes =
    [
        typeof(byte),
        typeof(sbyte),
        typeof(short),
        typeof(ushort),
        typeof(int),
        typeof(uint),
        typeof(long),
        typeof(ulong),
        typeof(char)
    ];

    private static readonly HashSet<Type> WideningTypes =
    [
        typeof(float),
        typeof(double),
        typeof(decimal),
        typeof(BigInteger)
    ];

    private static readonly Dictionary<(Type, Type), Func<object, object?>> CastOperators = new()
    {
        // byte
        { (typeof(byte), typeof(byte)), static x => (byte)x },
        { (typeof(byte), typeof(short)), static x => (short)(byte)x },
        { (typeof(byte), typeof(ushort)), static x => (ushort)(byte)x },
        { (typeof(byte), typeof(int)), static x => (int)(byte)x },
        { (typeof(byte), typeof(uint)), static x => (uint)(byte)x },
        { (typeof(byte), typeof(long)), static x => (long)(byte)x },
        { (typeof(byte), typeof(ulong)), static x => (ulong)(byte)x },
        { (typeof(byte), typeof(char)), static x => (char)(byte)x },
        // sbyte
        { (typeof(sbyte), typeof(sbyte)), static x => (sbyte)x },
        { (typeof(sbyte), typeof(short)), static x => (short)(sbyte)x },
        { (typeof(sbyte), typeof(int)), static x => (int)(sbyte)x },
        { (typeof(sbyte), typeof(long)), static x => (long)(sbyte)x },
        // short
        { (typeof(short), typeof(short)), static x => (short)x },
        { (typeof(short), typeof(int)), static x => (int)(short)x },
        { (typeof(short), typeof(long)), static x => (long)(short)x },
        // ushort
        { (typeof(ushort), typeof(ushort)), static x => (ushort)x },
        { (typeof(ushort), typeof(int)), static x => (int)(ushort)x },
        { (typeof(ushort), typeof(uint)), static x => (uint)(ushort)x },
        { (typeof(ushort), typeof(long)), static x => (long)(ushort)x },
        { (typeof(ushort), typeof(ulong)), static x => (ulong)(ushort)x },
        { (typeof(ushort), typeof(char)), static x => (char)(ushort)x },
        // int
        { (typeof(int), typeof(int)), static x => (int)x },
        { (typeof(int), typeof(long)), static x => (long)(int)x },
        // uint
        { (typeof(uint), typeof(uint)), static x => (uint)x },
        { (typeof(uint), typeof(long)), static x => (long)(uint)x },
        { (typeof(uint), typeof(ulong)), static x => (ulong)(uint)x },
        // long
        { (typeof(long), typeof(long)), static x => (long)x },
        { (typeof(long), typeof(ulong)), static x => (ulong)(long)x },
        // ulong
        { (typeof(ulong), typeof(ulong)), static x => (ulong)x }
    };

    [RequiresDynamicCode("EnumConverterFactory uses MakeGenericType at runtime.")]
    [RequiresUnreferencedCode("EnumConverterFactory uses reflection on enum types at runtime.")]
    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        var sourceEnumType = sourceType.GetEnumType();
        var targetEnumType = targetType.GetEnumType();

        if ((sourceEnumType is not null) && (targetEnumType is not null))
        {
            // Enum to Enum
            return CreateToEnumConverter(sourceEnumType, targetEnumType, targetType.IsNullableType() ? null : Enum.ToObject(targetEnumType, 0));
        }

        if (targetEnumType is not null)
        {
            // !Enum to Enum

            // String to Enum
            if (sourceType == typeof(string))
            {
                if (RuntimeFeature.IsDynamicCodeSupported)
                {
                    var converterType = targetType.IsNullableType() ? typeof(StringToNullableEnumConverter<>) : typeof(StringToEnumConverter<>);
                    return ((IConverter)Activator.CreateInstance(converterType.MakeGenericType(targetEnumType))!).Convert;
                }

                var defaultValue = targetType.IsNullableType() ? null : Enum.ToObject(targetEnumType, 0);
                return source => Enum.TryParse(targetEnumType, (string)source, out var value) ? value : defaultValue;
            }

            // Assignable
            if (UnderlyingTypes.Contains(sourceType))
            {
                return CreateToEnumConverter(sourceType, targetEnumType, targetType.IsNullableType() ? null : Enum.ToObject(targetEnumType, 0));
            }

            return null;
        }

        if (sourceEnumType is not null)
        {
            // Enum to !Enum

            // Enum to String
            if (targetType == typeof(string))
            {
                if (RuntimeFeature.IsDynamicCodeSupported)
                {
                    return ((IConverter)Activator.CreateInstance(typeof(EnumToStringConverter<>).MakeGenericType(sourceEnumType))!).Convert;
                }

                var aliases = FindAliases(sourceEnumType);
                if (aliases is null)
                {
                    return static source => source.ToString();
                }

                return source =>
                {
                    foreach (var alias in aliases)
                    {
                        if (alias.Key.Equals(source))
                        {
                            return alias.Value;
                        }
                    }

                    return source.ToString();
                };
            }

            // Enum to Numeric
            var isNullable = targetType.IsNullableType();
            var sourceUnderlyingType = Enum.GetUnderlyingType(sourceEnumType);
            var targetUnderlyingType = isNullable ? Nullable.GetUnderlyingType(targetType)! : targetType;
            if (CastOperators.TryGetValue((sourceUnderlyingType, targetUnderlyingType), out var converter))
            {
                return converter;
            }

            return WideningTypes.Contains(targetUnderlyingType)
                ? context.CreateConverter(sourceUnderlyingType, targetType)
                : NarrowingConverter.Find(sourceUnderlyingType, targetUnderlyingType)?.CreateConverter(isNullable);
        }

        return null;
    }

    [RequiresDynamicCode("EnumConverterFactory uses MakeGenericType at runtime.")]
    [RequiresUnreferencedCode("EnumConverterFactory uses reflection on enum types at runtime.")]
    Func<object, object?>? IConverterFactory.GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        var targetEnumType = targetType.GetEnumType();

        if (sourceType == typeof(string))
        {
            // String to Enum
            if (targetEnumType is not null)
            {
                if (RuntimeFeature.IsDynamicCodeSupported)
                {
                    return ((IConverter)Activator.CreateInstance(typeof(StringToEnumTryConverter<>).MakeGenericType(targetEnumType))!).Convert;
                }

                return source => Enum.TryParse(targetEnumType, (string)source, out var value) ? value : ConvertFailure.Value;
            }

            return null;
        }

        var sourceEnumType = sourceType.GetEnumType();
        if (targetEnumType is not null)
        {
            // Enum to Enum, Assignable
            return (sourceEnumType is not null) || UnderlyingTypes.Contains(sourceType)
                ? CreateToEnumConverter(sourceEnumType ?? sourceType, targetEnumType, ConvertFailure.Value)
                : null;
        }

        if (sourceEnumType is not null)
        {
            // Enum to Numeric
            var targetUnderlyingType = targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType)! : targetType;
            return NarrowingConverter.Find(Enum.GetUnderlyingType(sourceEnumType), targetUnderlyingType)?.CreateTryConverter();
        }

        return null;
    }

    [RequiresDynamicCode("EnumConverterFactory uses MakeGenericType at runtime.")]
    private static Func<object, object?> CreateToEnumConverter(Type sourceType, Type targetEnumType, object? failureValue)
    {
        var sourceUnderlyingType = sourceType.IsEnum ? Enum.GetUnderlyingType(sourceType) : sourceType;
        var narrowing = NarrowingConverter.Find(sourceUnderlyingType, Enum.GetUnderlyingType(targetEnumType));
        return narrowing is null
            ? source => Enum.ToObject(targetEnumType, source)
            : narrowing.CreateEnumConverter(targetEnumType, failureValue);
    }

    private static KeyValuePair<object, string>[]? FindAliases(Type enumType)
    {
        return Enum.GetValuesAsUnderlyingType(enumType) switch
        {
            byte[] values => FindAliases(enumType, values),
            sbyte[] values => FindAliases(enumType, values),
            short[] values => FindAliases(enumType, values),
            ushort[] values => FindAliases(enumType, values),
            int[] values => FindAliases(enumType, values),
            uint[] values => FindAliases(enumType, values),
            long[] values => FindAliases(enumType, values),
            ulong[] values => FindAliases(enumType, values),
            char[] values => FindAliases(enumType, values),
            _ => null
        };
    }

    private static KeyValuePair<object, string>[]? FindAliases<T>(Type enumType, T[] values)
        where T : struct, IEquatable<T>
    {
        var count = 0;
        for (var i = 1; i < values.Length; i++)
        {
            if (IsLastAlias(values, i))
            {
                count++;
            }
        }

        if (count == 0)
        {
            return null;
        }

        var names = Enum.GetNames(enumType);
        var aliases = new KeyValuePair<object, string>[count];
        var index = 0;
        for (var i = 1; i < values.Length; i++)
        {
            if (IsLastAlias(values, i))
            {
                aliases[index] = new KeyValuePair<object, string>(Enum.ToObject(enumType, values[i]), names[i]);
                index++;
            }
        }

        return aliases;
    }

    private static bool IsLastAlias<T>(T[] values, int index)
        where T : struct, IEquatable<T>
    {
        return values[index].Equals(values[index - 1]) && ((index == values.Length - 1) || !values[index + 1].Equals(values[index]));
    }

#pragma warning disable CA1812
    private sealed class EnumToStringConverter<T> : IConverter
        where T : struct, Enum
    {
        public object Convert(object source)
        {
            return Enums<T>.GetName((T)source);
        }
    }
#pragma warning restore CA1812

#pragma warning disable CA1812
    private sealed class StringToEnumConverter<T> : IConverter
        where T : struct, Enum
    {
        public object Convert(object source)
        {
            return Enums<T>.TryParseValue((string)source, out var value) ? value : default;
        }
    }
#pragma warning restore CA1812

#pragma warning disable CA1812
    private sealed class StringToNullableEnumConverter<T> : IConverter
        where T : struct, Enum
    {
        public object? Convert(object source)
        {
            return Enums<T>.TryParseValue((string)source, out var value) ? value : null;
        }
    }
#pragma warning restore CA1812

#pragma warning disable CA1812
    private sealed class StringToEnumTryConverter<T> : IConverter
        where T : struct, Enum
    {
        public object Convert(object source)
        {
            return Enums<T>.TryParseValue((string)source, out var value) ? value : ConvertFailure.Value;
        }
    }
#pragma warning restore CA1812
}
