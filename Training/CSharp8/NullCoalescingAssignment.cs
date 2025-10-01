namespace Training.CSharp8;

public class NullCoalescingAssignment
{
    public void Example()
    {
        string? message = null;

        // Assign only if null
        message ??= "Default Message";
        Console.WriteLine(message);

        // Won't overwrite as `message` is not null
        message ??= "Won't overwrite existing value";
        Console.WriteLine(message);

        // Will overwrite as `message` is null.
        message = null;
        message ??= "Will overwrite existing value";
        Console.WriteLine(message);
    }
}
