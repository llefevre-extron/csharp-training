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