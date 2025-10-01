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
    }
}