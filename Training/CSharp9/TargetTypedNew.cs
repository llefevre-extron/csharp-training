namespace Training.CSharp9;

public class TargetTypedNew
{
    public void Example()
    {
        // Old method.
        List<string> oldNames = new List<string>();

        // New method; type inferred from left-hand side
        List<string> names = new();
        names.Add("Alice");
        names.Add("Bob");

        Console.WriteLine(string.Join(", ", names));
    }
}