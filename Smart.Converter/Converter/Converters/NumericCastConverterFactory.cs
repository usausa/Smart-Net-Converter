namespace Smart.Converter.Converters;

using System.Diagnostics.CodeAnalysis;

public sealed class NumericCastConverterFactory : IConverterFactory
{
    private static readonly Dictionary<(Type, Type), Func<object, object?>> Converters = new()
    {
        // byte
        { (typeof(byte), typeof(short)), static x => (short)(byte)x },
        { (typeof(byte), typeof(ushort)), static x => (ushort)(byte)x },
        { (typeof(byte), typeof(int)), static x => (int)(byte)x },
        { (typeof(byte), typeof(uint)), static x => (uint)(byte)x },
        { (typeof(byte), typeof(long)), static x => (long)(byte)x },
        { (typeof(byte), typeof(ulong)), static x => (ulong)(byte)x },
        { (typeof(byte), typeof(char)), static x => (char)(byte)x },
        { (typeof(byte), typeof(double)), static x => (double)(byte)x },
        { (typeof(byte), typeof(float)), static x => (float)(byte)x },
        // sbyte
        { (typeof(sbyte), typeof(short)), static x => (short)(sbyte)x },
        { (typeof(sbyte), typeof(int)), static x => (int)(sbyte)x },
        { (typeof(sbyte), typeof(long)), static x => (long)(sbyte)x },
        { (typeof(sbyte), typeof(double)), static x => (double)(sbyte)x },
        { (typeof(sbyte), typeof(float)), static x => (float)(sbyte)x },
        // short
        { (typeof(short), typeof(int)), static x => (int)(short)x },
        { (typeof(short), typeof(long)), static x => (long)(short)x },
        { (typeof(short), typeof(double)), static x => (double)(short)x },
        { (typeof(short), typeof(float)), static x => (float)(short)x },
        // ushort
        { (typeof(ushort), typeof(int)), static x => (int)(ushort)x },
        { (typeof(ushort), typeof(uint)), static x => (uint)(ushort)x },
        { (typeof(ushort), typeof(long)), static x => (long)(ushort)x },
        { (typeof(ushort), typeof(ulong)), static x => (ulong)(ushort)x },
        { (typeof(ushort), typeof(char)), static x => (char)(ushort)x },
        { (typeof(ushort), typeof(double)), static x => (double)(ushort)x },
        { (typeof(ushort), typeof(float)), static x => (float)(ushort)x },
        // int
        { (typeof(int), typeof(long)), static x => (long)(int)x },
        { (typeof(int), typeof(double)), static x => (double)(int)x },
        { (typeof(int), typeof(float)), static x => (float)(int)x },
        // uint
        { (typeof(uint), typeof(long)), static x => (long)(uint)x },
        { (typeof(uint), typeof(ulong)), static x => (ulong)(uint)x },
        { (typeof(uint), typeof(double)), static x => (double)(uint)x },
        { (typeof(uint), typeof(float)), static x => (float)(uint)x },
        // long
        { (typeof(long), typeof(ulong)), static x => (ulong)(long)x },
        { (typeof(long), typeof(double)), static x => (double)(long)x },
        { (typeof(long), typeof(float)), static x => (float)(long)x },
        // ulong
        { (typeof(ulong), typeof(double)), static x => (double)(ulong)x },
        { (typeof(ulong), typeof(float)), static x => (float)(ulong)x },
        // char
        { (typeof(char), typeof(ushort)), static x => (ushort)(char)x },
        { (typeof(char), typeof(int)), static x => (int)(char)x },
        { (typeof(char), typeof(uint)), static x => (uint)(char)x },
        { (typeof(char), typeof(long)), static x => (long)(char)x },
        { (typeof(char), typeof(ulong)), static x => (ulong)(char)x },
        { (typeof(char), typeof(double)), static x => (double)(char)x },
        { (typeof(char), typeof(float)), static x => (float)(char)x },
        // double
        { (typeof(double), typeof(float)), static x => (float)(double)x },
        // float
        { (typeof(float), typeof(double)), static x => (double)(float)x }
    };

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        if (sourceType.IsValueType && targetType.IsValueType)
        {
            var isNullable = targetType.IsNullableType();
            var underlyingTargetType = isNullable ? Nullable.GetUnderlyingType(targetType)! : targetType;
            if (Converters.TryGetValue((sourceType, underlyingTargetType), out var converter))
            {
                return converter;
            }

            return NarrowingConverter.Find(sourceType, underlyingTargetType)?.CreateConverter(isNullable);
        }

        return null;
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    Func<object, object?>? IConverterFactory.GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        return NarrowingConverter.Find(sourceType, targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType)! : targetType)?.CreateTryConverter();
    }
}
