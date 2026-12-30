namespace Smart.Converter.Converters;

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

public sealed class DateTimeConverterFactory : IConverterFactory
{
    private static readonly long DateTimeMaxTicks = DateTime.MaxValue.Ticks;

    private static readonly Dictionary<Type, Func<object, object?>> DateTimeToTickConverter = new()
    {
        { typeof(long), static x => ((DateTime)x).Ticks },
        { typeof(ulong), static x => (ulong)((DateTime)x).Ticks },
        { typeof(double), static x => (double)((DateTime)x).Ticks },
        { typeof(float), static x => (float)((DateTime)x).Ticks },
        { typeof(decimal), static x => (decimal)((DateTime)x).Ticks },
        { typeof(BigInteger), static x => new BigInteger(((DateTime)x).Ticks) }
    };

    private static readonly Dictionary<Type, Func<object, object?>> DateTimeOffsetToTickConverter = new()
    {
        { typeof(long), static x => ((DateTimeOffset)x).Ticks },
        { typeof(ulong), static x => (ulong)((DateTimeOffset)x).Ticks },
        { typeof(double), static x => (double)((DateTimeOffset)x).Ticks },
        { typeof(float), static x => (float)((DateTimeOffset)x).Ticks },
        { typeof(decimal), static x => (decimal)((DateTimeOffset)x).Ticks },
        { typeof(BigInteger), static x => new BigInteger(((DateTimeOffset)x).Ticks) }
    };

    private static readonly Dictionary<Type, Func<object, object?>> TimeSpanToTickConverter = new()
    {
        { typeof(long), static x => ((TimeSpan)x).Ticks },
        { typeof(double), static x => (double)((TimeSpan)x).Ticks },
        { typeof(float), static x => (float)((TimeSpan)x).Ticks },
        { typeof(decimal), static x => (decimal)((TimeSpan)x).Ticks },
        { typeof(BigInteger), static x => new BigInteger(((TimeSpan)x).Ticks) }
    };

    //--------------------------------------------------------------------------------
    // Helper
    //--------------------------------------------------------------------------------

    private static bool TryCreateDateTimeOffset(DateTime value, out DateTimeOffset result)
    {
        var offset = value.Kind == DateTimeKind.Utc ? TimeSpan.Zero : TimeZoneInfo.Local.GetUtcOffset(value);
        if ((ulong)(value.Ticks - offset.Ticks) > (ulong)DateTimeMaxTicks)
        {
            result = default;
            return false;
        }

        result = new DateTimeOffset(value.Ticks, offset);
        return true;
    }

    private static bool TryParseDateOnly(string value, out DateOnly result)
    {
        if (DateOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
        {
            return true;
        }

        var ret = DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind | DateTimeStyles.NoCurrentDateDefault, out var dateTime) &&
                  ((dateTime.Year > 1) || (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var current) && (current == dateTime)));
        result = ret ? DateOnly.FromDateTime(dateTime) : default;
        return ret;
    }

    private static bool TryParseTimeOnly(string value, out TimeOnly result)
    {
        var ret = DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dateTime);
        result = TimeOnly.FromDateTime(dateTime);
        return ret;
    }

    private static DateTime CreateDateTime(DateTimeOffset value)
    {
        if (value.Offset == TimeSpan.Zero)
        {
            return value.UtcDateTime;
        }

        var dateTime = value.DateTime;
        return value.Offset == TimeZoneInfo.Local.GetUtcOffset(dateTime) ? DateTime.SpecifyKind(dateTime, DateTimeKind.Local) : dateTime;
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    public Func<object, object?>? GetConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        // From DateTime
        if (sourceType == typeof(DateTime))
        {
            // DateTime to String
            if (targetType == typeof(string))
            {
                return static x => ((DateTime)x).ToString("O", CultureInfo.InvariantCulture);
            }

            var underlyingTargetType = targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType) : targetType;

            // DateTime to DateTimeOffset(Nullable)
            if (underlyingTargetType == typeof(DateTimeOffset))
            {
                var defaultValue = targetType.IsNullableType() ? null : (object)default(DateTimeOffset);
                return x => TryCreateDateTimeOffset((DateTime)x, out var result) ? result : defaultValue;
            }

            // DateTime to DateOnly/TimeOnly(Nullable)
            if (underlyingTargetType == typeof(DateOnly))
            {
                return static x => DateOnly.FromDateTime((DateTime)x);
            }

            if (underlyingTargetType == typeof(TimeOnly))
            {
                return static x => TimeOnly.FromDateTime((DateTime)x);
            }

            // DateTime to numeric
            return DateTimeToTickConverter.TryGetValue(underlyingTargetType!, out var converter)
                ? converter
                : NarrowingConverter.Find<DateTimeTickReader, long>(underlyingTargetType!)?.CreateConverter(targetType.IsNullableType());
        }

        // From DateTimeOffset
        if (sourceType == typeof(DateTimeOffset))
        {
            // DateTimeOffset to String
            if (targetType == typeof(string))
            {
                return static x => ((DateTimeOffset)x).ToString("O", CultureInfo.InvariantCulture);
            }

            var underlyingTargetType = targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType) : targetType;

            // DateTimeOffset to DateTime(Nullable)
            if (underlyingTargetType == typeof(DateTime))
            {
                return static x => CreateDateTime((DateTimeOffset)x);
            }

            // DateTimeOffset to DateOnly/TimeOnly(Nullable)
            if (underlyingTargetType == typeof(DateOnly))
            {
                return static x => DateOnly.FromDateTime(((DateTimeOffset)x).DateTime);
            }

            if (underlyingTargetType == typeof(TimeOnly))
            {
                return static x => TimeOnly.FromDateTime(((DateTimeOffset)x).DateTime);
            }

            // DateTimeOffset to numeric
            return DateTimeOffsetToTickConverter.TryGetValue(underlyingTargetType!, out var converter)
                ? converter
                : NarrowingConverter.Find<DateTimeOffsetTickReader, long>(underlyingTargetType!)?.CreateConverter(targetType.IsNullableType());
        }

        // From TimeSpan
        if (sourceType == typeof(TimeSpan))
        {
            // TimeSpan to String
            if (targetType == typeof(string))
            {
                return static x => ((TimeSpan)x).ToString();
            }

            var underlyingTargetType = targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType)! : targetType;

            // TimeSpan to numeric
            return TimeSpanToTickConverter.TryGetValue(underlyingTargetType, out var converter)
                ? converter
                : NarrowingConverter.Find<TimeSpanTickReader, long>(underlyingTargetType)?.CreateConverter(targetType.IsNullableType());
        }

        // From string
        if (sourceType == typeof(string))
        {
            var underlyingTargetType = targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType)! : targetType;

            // String to DateTime(Nullable)
            if (underlyingTargetType == typeof(DateTime))
            {
                var defaultValue = targetType.IsNullableType() ? null : (object)default(DateTime);
                return x => DateTime.TryParse((string)x, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result) ? result : defaultValue;
            }

            // String to DateTimeOffset(Nullable)
            if (underlyingTargetType == typeof(DateTimeOffset))
            {
                var defaultValue = targetType.IsNullableType() ? null : (object)default(DateTimeOffset);
                return x => DateTimeOffset.TryParse((string)x, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result) ? result : defaultValue;
            }

            // String to DateOnly(Nullable)
            if (underlyingTargetType == typeof(DateOnly))
            {
                var defaultValue = targetType.IsNullableType() ? null : (object)default(DateOnly);
                return x => TryParseDateOnly((string)x, out var result) ? result : defaultValue;
            }

            // String to TimeOnly(Nullable)
            if (underlyingTargetType == typeof(TimeOnly))
            {
                var defaultValue = targetType.IsNullableType() ? null : (object)default(TimeOnly);
                return x => TryParseTimeOnly((string)x, out var result) ? result : defaultValue;
            }

            // String to TimeSpan(Nullable)
            if (underlyingTargetType == typeof(TimeSpan))
            {
                var defaultValue = targetType.IsNullableType() ? null : (object)default(TimeSpan);
                return x => TimeSpan.TryParse((string)x, CultureInfo.InvariantCulture, out var result) ? result : defaultValue;
            }

            return null;
        }

        // From Numeric to DateTime/DateTimeOffset/TimeSpan(Nullable)
        return CreateFromTickConverter(sourceType, targetType, false);
    }

    [RequiresDynamicCode("Converter factories use MakeGenericType/MakeGenericMethod at runtime.")]
    [RequiresUnreferencedCode("Converter factories use reflection to discover types at runtime.")]
    Func<object, object?>? IConverterFactory.GetTryConverter(IObjectConverter context, Type sourceType, Type targetType)
    {
        var underlyingTargetType = targetType.IsNullableType() ? Nullable.GetUnderlyingType(targetType)! : targetType;

        // From DateTime
        if (sourceType == typeof(DateTime))
        {
            // DateTime to DateTimeOffset(Nullable)
            if (underlyingTargetType == typeof(DateTimeOffset))
            {
                return static x => TryCreateDateTimeOffset((DateTime)x, out var result) ? result : ConvertFailure.Value;
            }

            // DateTime to numeric
            return NarrowingConverter.Find<DateTimeTickReader, long>(underlyingTargetType)?.CreateTryConverter();
        }

        // From DateTimeOffset
        if (sourceType == typeof(DateTimeOffset))
        {
            return NarrowingConverter.Find<DateTimeOffsetTickReader, long>(underlyingTargetType)?.CreateTryConverter();
        }

        // From TimeSpan
        if (sourceType == typeof(TimeSpan))
        {
            return NarrowingConverter.Find<TimeSpanTickReader, long>(underlyingTargetType)?.CreateTryConverter();
        }

        // From string
        if (sourceType == typeof(string))
        {
            // String to DateTime(Nullable)
            if (underlyingTargetType == typeof(DateTime))
            {
                return static x => DateTime.TryParse((string)x, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result) ? result : ConvertFailure.Value;
            }

            // String to DateTimeOffset(Nullable)
            if (underlyingTargetType == typeof(DateTimeOffset))
            {
                return static x => DateTimeOffset.TryParse((string)x, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result) ? result : ConvertFailure.Value;
            }

            // String to DateOnly(Nullable)
            if (underlyingTargetType == typeof(DateOnly))
            {
                return static x => TryParseDateOnly((string)x, out var result) ? result : ConvertFailure.Value;
            }

            // String to TimeOnly(Nullable)
            if (underlyingTargetType == typeof(TimeOnly))
            {
                return static x => TryParseTimeOnly((string)x, out var result) ? result : ConvertFailure.Value;
            }

            // String to TimeSpan(Nullable)
            if (underlyingTargetType == typeof(TimeSpan))
            {
                return static x => TimeSpan.TryParse((string)x, CultureInfo.InvariantCulture, out var result) ? result : ConvertFailure.Value;
            }

            return null;
        }

        // From Numeric to DateTime/DateTimeOffset/TimeSpan(Nullable)
        return CreateFromTickConverter(sourceType, targetType, true);
    }

    private static Func<object, object?>? CreateFromTickConverter(Type sourceType, Type targetType, bool useFailure)
    {
        if (sourceType == typeof(byte))
        {
            return FromTickConverter<byte>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(sbyte))
        {
            return FromTickConverter<sbyte>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(short))
        {
            return FromTickConverter<short>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(ushort))
        {
            return FromTickConverter<ushort>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(int))
        {
            return FromTickConverter<int>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(uint))
        {
            return FromTickConverter<uint>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(long))
        {
            return FromTickConverter<long>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(ulong))
        {
            return FromTickConverter<ulong>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(char))
        {
            return FromTickConverter<char>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(double))
        {
            return FromTickConverter<double>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(float))
        {
            return FromTickConverter<float>.Create(targetType, useFailure);
        }

        if (sourceType == typeof(decimal))
        {
            return FromTickConverter<decimal>.Create(targetType, useFailure);
        }

        return null;
    }

    private readonly struct DateTimeTickReader : ISourceReader<long>
    {
        public static long Read(object source) => ((DateTime)source).Ticks;
    }

    private readonly struct DateTimeOffsetTickReader : ISourceReader<long>
    {
        public static long Read(object source) => ((DateTimeOffset)source).Ticks;
    }

    private readonly struct TimeSpanTickReader : ISourceReader<long>
    {
        public static long Read(object source) => ((TimeSpan)source).Ticks;
    }

    private static class FromTickConverter<TSource>
        where TSource : struct, INumber<TSource>, IMinMaxValue<TSource>
    {
        public static Func<object, object?>? Create(Type targetType, bool useFailure)
        {
            if (targetType == typeof(DateTime))
            {
                return useFailure
                    ? static x => TryGetDateTime(x, out var result) ? result : ConvertFailure.Value
                    : static x => TryGetDateTime(x, out var result) ? result : default;
            }

            if (targetType == typeof(DateTime?))
            {
                return useFailure
                    ? static x => TryGetDateTime(x, out var result) ? result : ConvertFailure.Value
                    : static x => TryGetDateTime(x, out var result) ? result : default(DateTime?);
            }

            if (targetType == typeof(DateTimeOffset))
            {
                return useFailure
                    ? static x => TryGetDateTimeOffset(x, out var result) ? result : ConvertFailure.Value
                    : static x => TryGetDateTimeOffset(x, out var result) ? result : default;
            }

            if (targetType == typeof(DateTimeOffset?))
            {
                return useFailure
                    ? static x => TryGetDateTimeOffset(x, out var result) ? result : ConvertFailure.Value
                    : static x => TryGetDateTimeOffset(x, out var result) ? result : default(DateTimeOffset?);
            }

            if (targetType == typeof(TimeSpan))
            {
                return useFailure
                    ? static x => TryGetTicks(x, out var ticks) ? new TimeSpan(ticks) : ConvertFailure.Value
                    : static x => TryGetTicks(x, out var ticks) ? new TimeSpan(ticks) : default;
            }

            if (targetType == typeof(TimeSpan?))
            {
                return useFailure
                    ? static x => TryGetTicks(x, out var ticks) ? new TimeSpan(ticks) : ConvertFailure.Value
                    : static x => TryGetTicks(x, out var ticks) ? new TimeSpan(ticks) : default(TimeSpan?);
            }

            return null;
        }

        private static bool TryGetTicks(object source, out long ticks) =>
            NarrowingConverter.TryCast((TSource)source, out ticks);

        private static bool TryGetDateTime(object source, out DateTime result)
        {
            if (TryGetTicks(source, out var ticks) && ((ulong)ticks <= (ulong)DateTimeMaxTicks))
            {
                result = new DateTime(ticks);
                return true;
            }

            result = default;
            return false;
        }

        private static bool TryGetDateTimeOffset(object source, out DateTimeOffset result)
        {
            if (TryGetDateTime(source, out var value))
            {
                return TryCreateDateTimeOffset(value, out result);
            }

            result = default;
            return false;
        }
    }
}
