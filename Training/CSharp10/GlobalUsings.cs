namespace Training.CSharp10;

public class GlobalUsings
{
    public void Example()
    {
        // Namespace available everywhere without repeating
        // Removing namespace from `GlobalUsings.cs` will cause an error.
        Debug.Fail(string.Empty);
    }
}

// - Global usings let you declare using directives once and apply them project-wide.
// - Syntax: global using Namespace; in any .cs file (commonly GlobalUsings.cs).
// - Reduces per-file boilerplate; applies to all files compiled in the project.
// - Supports aliases and static usings: global using static Math; global using IO = System.IO;