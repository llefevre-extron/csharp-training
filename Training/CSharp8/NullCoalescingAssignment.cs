namespace Training.CSharp8;

public class NullCoalescingAssignment
{
    public void Example()
    {
        string? message = null;

        // Assign only if null
        message ??= "Default Message";
        Console.WriteLine(message);

        message ??= "Won't overwrite existing value";
        Console.WriteLine(message);
    }
}
