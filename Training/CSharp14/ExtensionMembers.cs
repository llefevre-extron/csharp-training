namespace Training.CSharp14;

public class ExtensionMembers
{
    public void Example()
    {
        IEnumerable<string> list = new List<string>();

        // Extension methods
        list.IsNotEmpty();

        // Extension block members
        _ = list.IsEmpty;
        list.Where(source => source.Any());

        // Static extension block members
        _ = IEnumerable<string>.Identity;
        IEnumerable<string>.Combine(["1", "2"], ["3", "4"]);
    }
}

public static class Enumerable
{
    // Regular extension method
    public static bool IsNotEmpty<T>(this IEnumerable<T> source)
    {
        return source.Any();
    }

    // Extension block; extension members for IEnumerable<TSource>
    extension<TSource>(IEnumerable<TSource> source)
    {
        // Extension property:
        public bool IsEmpty => !source.Any();

        // Extension method:
        public IEnumerable<TSource> Where(Func<TSource, bool> predicate) => null!;
    }

    // Static extension block; static extension members for IEnumerable<Source>
    extension<TSource>(IEnumerable<TSource>)
    {
        // Static extension property:
        public static IEnumerable<TSource> Identity => null!;

        // Static extension method:
        public static IEnumerable<TSource> Combine(IEnumerable<TSource> first, IEnumerable<TSource> second) => null!;
    }
}

// - New syntax enables you to declare extension properties in addition to extension methods.
// - Can also declare extension members that extend the type (static members), rather than an instance of the type.
