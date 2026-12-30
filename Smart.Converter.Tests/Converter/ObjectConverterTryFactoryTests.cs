namespace Smart.Converter;

using System.Numerics;

using Smart.ComponentModel;
using Smart.Converter.Converters;
using Smart.Converter.Types;

public sealed class ObjectConverterTryFactoryTests
{
    public static TheoryData<object, Type, Type[]> Failures => new()
    {
        { "x", typeof(bool), [typeof(BooleanConverterFactory)] },
        { "x", typeof(DateTime), [typeof(DateTimeConverterFactory)] },
        { "x", typeof(Guid), [typeof(GuidConverterFactory)] },
        { "x", typeof(decimal), [typeof(DecimalConverterFactory)] },
        { "x", typeof(BigInteger), [typeof(BigIntegerConverterFactory)] },
        { 300, typeof(byte), [typeof(NumericCastConverterFactory)] },
        { "x", typeof(int), [typeof(NumericParseConverterFactory)] },
        { "x", typeof(DayOfWeek), [typeof(EnumConverterFactory)] },
        { new List<string> { "x" }, typeof(List<int>), [typeof(EnumerableConverterFactory), typeof(NumericParseConverterFactory)] },
        { new NotificationValue<string>("x"), typeof(int), [typeof(ValueHolderConverterFactory), typeof(NumericParseConverterFactory)] },
        { "x", typeof(ParsableStructType), [typeof(ParsableConverterFactory)] },
        { -1, typeof(ConstructorClassType), [typeof(ConstructorConverterFactory)] }
    };

    [Theory]
    [MemberData(nameof(Failures))]
    public void FailureUsesTryConverterOfFactory(object value, Type targetType, Type[] factoryTypes)
    {
        var converter = new TestObjectConverter();
        Assert.False(converter.TryConvert(value, targetType, out _));
        Assert.True(converter.UsedIn(factoryTypes));
    }
}
