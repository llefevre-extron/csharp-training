// ReSharper disable ConditionIsAlwaysTrueOrFalse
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

        // Above is the equivalent of:
        if (message == null)
            message = "Message";
    }
}

// - Null-coalescing assignment (??=) assigns the right-hand value only if the left-hand side is null.
// - Equivalent to: if (x is null) x = value; then evaluates to the new value of x.
// - Works with reference types and nullable value types: T?.
// - Common for lazy initialization: dict[key] ??= new List<T>();
// - Right-hand side is not evaluated at all if the left-hand side is non-null.