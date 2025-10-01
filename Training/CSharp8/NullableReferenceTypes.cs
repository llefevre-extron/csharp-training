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
    }

    private string? GetNumberAsString(int? value)
    {
        if (value == null)
            return null;

        return value.ToString();
    }
}
