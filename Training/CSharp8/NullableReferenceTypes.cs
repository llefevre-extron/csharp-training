using System.Diagnostics.CodeAnalysis;

#pragma warning disable CS0219 // Variable is assigned but its value is never used
namespace Training.CSharp8;

public class NullableReferenceTypes
{
    public void Example()
    {
        // We mark the string with a ? to show that it can be null.
        string? valueStr = GetNumberAsString(null);
        Console.WriteLine(valueStr?.Length);

        // If we don't use ?, then we get a warning as the variable can be null, and we'd get a NullReferenceException.
        Console.WriteLine(valueStr.Length);

        // Can use ! to ignore the warning (not recommended).
        Console.WriteLine(valueStr!.Length);

        // We get a warning here as we are trying to assign null to a non-nullable type.
        string otherValueStr = "value string";
        otherValueStr = null;

        // Warning here as we are trying to assign null when [DisallowNull] is present.
        // Useful for when the return value might be null, but we don't want to allow setting null.
        MyProperty = null;
    }

    private string? GetNumberAsString(int? value)
    {
        if (value == null)
            return null;

        return value.ToString();
    }

    [DisallowNull]
    public string? MyProperty { get; set; }
}


// - Nullable reference types add null-safety for reference types: string? vs string.
// - Enable with <Nullable>enable</Nullable> (project) or #nullable enable (file/region).
// - Non-nullable references must not be assigned null; compiler warns on possible null misuse.
// - Use ? to allow null (T?), ! to suppress a warning (null-forgiving), and ?. for safety.
// - Attributes like [MaybeNull], [NotNull], [DisallowNull] refine flow analysis.
// - Aim: make nullability explicit and catch null-related bugs at compile time.