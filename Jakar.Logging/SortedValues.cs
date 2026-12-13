// Jakar.Extensions :: Jakar.Logging
// 12/13/2026

using Serilog.Events;



namespace Jakar.Extensions;


/// <summary> Sorted Serilog values without LINQ: one exact-size array per call, a stable insertion sort (same order as <c> OrderBy </c>, which these replace; the inputs are a handful of tags or events). </summary>
internal static class SortedValues
{
    public static LogEventPropertyValue[] Events( IEnumerable<ActivityEvent> events )
    {
        ActivityEvent[] items = ToArray(events);
        for ( int i = 1; i < items.Length; i++ )
        {
            ActivityEvent item = items[i];
            int           j    = i - 1;
            while ( j >= 0 && items[j].Timestamp > item.Timestamp ) { items[j + 1] = items[j--]; }

            items[j + 1] = item;
        }

        LogEventPropertyValue[] values = new LogEventPropertyValue[items.Length];
        for ( int i = 0; i < items.Length; i++ ) { values[i] = Enricher.GetPropertyValue(items[i]); }

        return values;
    }
    public static LogEventProperty[] Properties( IEnumerable<KeyValuePair<string, string?>> pairs )
    {
        KeyValuePair<string, string?>[] items = ToArray(pairs);
        SortByKey(items);

        LogEventProperty[] values = new LogEventProperty[items.Length];
        for ( int i = 0; i < items.Length; i++ ) { values[i] = Enricher.GetProperty(items[i]); }

        return values;
    }
    public static LogEventProperty[] Properties( IEnumerable<KeyValuePair<string, object?>> pairs )
    {
        KeyValuePair<string, object?>[] items = ToArray(pairs);
        SortByKey(items);

        LogEventProperty[] values = new LogEventProperty[items.Length];
        for ( int i = 0; i < items.Length; i++ ) { values[i] = Enricher.GetPropertyValue(items[i]); }

        return values;
    }


    private static void SortByKey<TValue>( KeyValuePair<string, TValue>[] items )
    {
        Comparer<string> comparer = Comparer<string>.Default; // OrderBy(x => x.Key) used the default comparer
        for ( int i = 1; i < items.Length; i++ )
        {
            KeyValuePair<string, TValue> item = items[i];
            int                          j    = i - 1;
            while ( j >= 0 && comparer.Compare(items[j].Key, item.Key) > 0 ) { items[j + 1] = items[j--]; }

            items[j + 1] = item;
        }
    }
    private static T[] ToArray<T>( IEnumerable<T> source ) => source switch
                                                              {
                                                                  T[] { Length: 0 } => [],
                                                                  ICollection<T> { Count: 0 } => [],
                                                                  _ => [.. source]
                                                              };
}
