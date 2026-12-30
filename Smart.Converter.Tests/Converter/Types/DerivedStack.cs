namespace Smart.Converter.Types;

public sealed class DerivedStack : Stack<int>
{
    public DerivedStack(IEnumerable<int> source)
        : base(source)
    {
    }
}
