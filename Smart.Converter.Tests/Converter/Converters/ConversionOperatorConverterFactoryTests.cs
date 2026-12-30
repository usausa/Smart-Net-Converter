namespace Smart.Converter.Converters;

using Smart.Converter.Types;

public sealed class ConversionOperatorConverterFactoryTests
{
    //--------------------------------------------------------------------------------
    // Implicit
    //--------------------------------------------------------------------------------

    [Fact]
    public void ConvertImplicitToInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<int>(new ImplicitType { Value = 1 }));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertImplicitToIntNullable()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<int?>(new ImplicitType { Value = 1 }));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertIntToImplicit()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<ImplicitType>(1).Value);
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertIntToImplicitNullable()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<ImplicitType?>(1)?.Value);
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertNullableImplicitToIntNullable()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<int?>(new NullableImplicitType { Value = 1 }));
        Assert.Null(converter.Convert<int?>(new NullableImplicitType { Value = null }));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertIntToNullableImplicit()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<NullableImplicitType>(1).Value);
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertIntToNullableImplicitNullable()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<NullableImplicitType?>(1)?.Value);
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    //--------------------------------------------------------------------------------
    // Explicit
    //--------------------------------------------------------------------------------

    [Fact]
    public void ConvertExplicitToInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<int>(new ExplicitType { Value = 1 }));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertExplicitToIntNullable()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<int?>(new ExplicitType { Value = 1 }));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertIntToExplicit()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<ExplicitType>(1).Value);
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertIntToExplicitNullable()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<ExplicitType?>(1)?.Value);
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertNullableExplicitToIntNullable()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<int?>(new NullableExplicitType { Value = 1 }));
        Assert.Null(converter.Convert<int?>(new NullableExplicitType { Value = null }));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertIntToNullableExplicit()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<NullableExplicitType>(1).Value);
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertIntToNullableExplicitNullable()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<NullableExplicitType?>(1)?.Value);
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    //--------------------------------------------------------------------------------
    // Other
    //--------------------------------------------------------------------------------

    [Fact]
    public void ConvertInParameterImplicitToInt()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(1, converter.Convert<int>(new InParameterImplicitType { Value = 1 }));
        Assert.Equal(2, converter.Convert<int>(new InParameterImplicitType { Value = 2 }));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertWithThrowingOperatorReturnsDefault()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(0, converter.Convert<ThrowingExplicitType>(1L).Value);
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertWithThrowingOperatorToNullableReturnsNull()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert<ThrowingExplicitType?>(1L));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertWithThrowingInParameterOperatorReturnsDefault()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(0, converter.Convert<int>(new ThrowingExplicitType { Value = 1 }));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertWithThrowingInParameterOperatorToNullableReturnsNull()
    {
        var converter = new TestObjectConverter();
        Assert.Null(converter.Convert<int?>(new ThrowingExplicitType { Value = 1 }));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    //--------------------------------------------------------------------------------
    // Checked
    //--------------------------------------------------------------------------------

    [Fact]
    public void ConvertWithCheckedOperatorOutOfRangeFails()
    {
        var converter = new ObjectConverter();
        (object, Type)[] values =
        [
            ((Int128)300, typeof(byte)),
            (UInt128.MaxValue, typeof(int)),
            (-1, typeof(UInt128)),
            (Half.NaN, typeof(int)),
            ((Half)300, typeof(byte)),
            (1e300, typeof(Int128))
        ];
        foreach (var (value, targetType) in values)
        {
            var nullableType = typeof(Nullable<>).MakeGenericType(targetType);
            Assert.Equal(Activator.CreateInstance(targetType), converter.Convert(value, targetType));
            Assert.Null(converter.Convert(value, nullableType));
            Assert.False(converter.TryConvert(value, targetType, out _));
            Assert.False(converter.TryConvert(value, nullableType, out _));
        }
    }

    [Fact]
    public void ConvertWithSeveralOperators()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(2, converter.Convert<int>(default(MixedOperatorType)));
        Assert.Equal(2, converter.Convert<int?>(default(MixedOperatorType)));
        Assert.Equal(4L, converter.Convert<long?>(default(MixedOperatorType)));
        Assert.Equal(5L, converter.Convert<long>(default(MixedOperatorType)));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }

    [Fact]
    public void ConvertWithCheckedOperatorInRange()
    {
        var converter = new TestObjectConverter();
        Assert.Equal(255, converter.Convert<byte>((Int128)255));
        Assert.Equal(UInt128.One, converter.Convert<UInt128>(1));
        Assert.Equal(2, converter.Convert<int>((Half)2.5));
        Assert.Equal((Half)1.5, converter.Convert<Half>(1.5));
        Assert.True(converter.UsedOnly<ConversionOperatorConverterFactory>());
    }
}
