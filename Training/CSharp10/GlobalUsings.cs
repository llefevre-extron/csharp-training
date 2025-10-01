namespace Training.CSharp10;

public class GlobalUsings
{
    public void Example()
    {
        // Namespace available everywhere without repeating
        double result = Math.Max(1, 2);
        Debug.Fail("");
    }
}

// Removing namespace from `GlobalUsings.cs` will cause an error.