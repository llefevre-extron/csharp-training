namespace Training.CSharp8;

public class UsingDeclarations
{
    public void Example()
    {
        // Old way:
        using (var reader1 = new StreamReader("data.txt"))
        {
            Console.WriteLine(reader1.ReadLine());
        }

        // New way with using declaration (Automatically disposed at end of scope)
        using var reader2 = new StreamReader("data.txt");
        Console.WriteLine(reader2.ReadLine());
    }
}

// - Using declarations dispose resources at scope end without a nesting block.
// - Syntax: using var stream = new FileStream(...); // disposed when scope exits
// - Works with types implementing IDisposable or IAsyncDisposable (await using for async).
// - Reduces indentation vs. using statement; lifetime is the enclosing scope.