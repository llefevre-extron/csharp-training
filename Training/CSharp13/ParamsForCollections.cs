namespace Training.CSharp13;

public class ParamsForCollections
{
    public void Example()
    {
        PrintAll(1, 2, 3, 4);
        PrintAllAgain(1, 2, 3, 4);
    }

    // Params with collections (new)
    private static void PrintAll(params List<int> values)
    {
        foreach (int v in values)
            Console.Write($"{v} ");
    }

    // Params with arrays (already existed)
    private static void PrintAllAgain(params int[] values)
    {
        foreach (int v in values)
            Console.Write($"{v} ");
    }
}

// - Params is no longer limited to array types; can now use with any recognised collection type.
// - Includes any types that implement IEnumerable