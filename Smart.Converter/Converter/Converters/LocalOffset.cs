namespace Smart.Converter.Converters;

internal static class LocalOffset
{
    private static Entry entry = new(TimeZoneInfo.Utc);

    public static TimeSpan Get(DateTime value)
    {
        var local = TimeZoneInfo.Local;
        var current = entry;
        if (!ReferenceEquals(current.TimeZone, local))
        {
            current = new Entry(local);
            entry = current;
        }

        return current.IsFixed ? current.Offset : local.GetUtcOffset(value);
    }

    private sealed class Entry
    {
        public TimeZoneInfo TimeZone { get; }

        public bool IsFixed { get; }

        public TimeSpan Offset { get; }

        public Entry(TimeZoneInfo timeZone)
        {
            TimeZone = timeZone;
            IsFixed = timeZone.GetAdjustmentRules().Length == 0;
            Offset = timeZone.BaseUtcOffset;
        }
    }
}
