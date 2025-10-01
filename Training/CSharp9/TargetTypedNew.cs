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

        // Method return infers the type
        names = GetList();
    }

    private static List<string> GetList()
    {
        return new();
    }
}

// - Target-typed new lets you omit the type in object creation when the target type is known.
// - Syntax: Type t = new(...); or return new(...); parameter and tuple contexts also work.
// - Improves readability and reduces repetition.
// - Works with generics and nullable types; not allowed when the target type is ambiguous.