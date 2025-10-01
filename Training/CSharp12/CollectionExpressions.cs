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