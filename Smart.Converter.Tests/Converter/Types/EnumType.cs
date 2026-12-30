namespace Smart.Converter.Types;

public enum Enum1Type
{
    Zero,
    One,
    Two
}

public enum Enum2Type
{
    Zero,
    One,
    Minus = -1
}

#pragma warning disable CA1028
public enum ByteEnumType : byte
{
    Zero,
    One
}

public enum SByteEnumType : sbyte
{
    Min = SByte.MinValue,
    Zero = 0,
    Max = SByte.MaxValue
}

public enum ShortEnumType : short
{
    Min = Int16.MinValue,
    Zero = 0,
    Max = Int16.MaxValue
}

public enum UShortEnumType : ushort
{
    Zero,
    One
}

public enum UIntEnumType : uint
{
    Zero,
    Max = UInt32.MaxValue
}

public enum LongEnumType : long
{
    Min = Int64.MinValue,
    Zero = 0,
    Max = Int64.MaxValue
}

public enum ULongEnumType : ulong
{
    Zero,
    Max = UInt64.MaxValue
}
#pragma warning restore CA1028

[Flags]
public enum FlagsEnum1Type
{
    None,
    Value1 = 0x01,
    Value2 = 0x02,
    Value4 = 0x04
}

[Flags]
public enum FlagsEnum2Type
{
    None,
    Value1 = 0x01,
    Value2 = 0x02,
    Value8 = 0x08
}

public enum AliasEnumType
{
    Zero,
    One,
    Uno = One
}
