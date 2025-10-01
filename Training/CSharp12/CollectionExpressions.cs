// ReSharper disable UseCollectionExpression
namespace Training.CSharp12;

public class CollectionExpressions
{
    public void Example()
    {
        // Collection initialiser (old method)
        List<string> names1 = new List<string>() { "Alice", "Bob", "Charlie" };
        Console.WriteLine(string.Join(", ", names1));

        // Collection expression (new method)
        List<string> names2 = ["Alice", "Bob", "Charlie"];
        Console.WriteLine(string.Join(", ", names2));

        // Spread element to combine all elements.
        int[] row0 = [1, 2, 3];
        int[] row1 = [4, 5, 6];
        int[] row2 = [7, 8, 9];
        int[] allRows = [.. row0, .. row1, .. row2];
    }
}

// - Collection expressions create collections with [elem, ...] syntax (e.g., int[] a = [1, 2]).
// - Target-typed: the surrounding type determines the created collection (array, List<T>, Span<T>, etc.).
// - Supports spreads to compose: [.. existing, 4, 5]; and nested collections.
// - Works in assignments, returns, arguments, and initializers; reduces boilerplate vs. new List<T> { ... }.
// - Fails if the target type can't be constructed from the elements/spreads.