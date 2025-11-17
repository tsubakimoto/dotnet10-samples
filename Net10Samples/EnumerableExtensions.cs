namespace Net10Samples;

public static class EnumerableExtensions
{
    // extensions member usage
    extension<TSource>(IEnumerable<TSource> source)
    {
        public bool IsEmpty() => !source.Any();

        public void ForEach(Action<TSource> action)
        {
            foreach (var item in source)
            {
                action(item);
            }
        }
    }
}
