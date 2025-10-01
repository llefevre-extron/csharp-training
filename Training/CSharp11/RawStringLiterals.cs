namespace Training.CSharp11;

public class RawStringLiterals
{
    public void Example()
    {
        const string AUTHOR = "Alice";
        const string XML = $"""
                            <book>
                              <title>Example</title>
                              <author>{AUTHOR}</author>
                            </book>
                            """;

        Console.WriteLine(XML);
    }
}

// - Raw string literals use triple quotes: """ ... """ for verbatim, multi-line text.
// - Preserve whitespace, newlines, and quotes without escapes; backslashes are literal.
// - Interpolation requires $ before the opening quotes: $""" ... {expr} ... """.
// - To include """ inside, increase delimiter quotes on both ends and inside content.
// - Great for JSON, XML, regex, and embedded code blocks with minimal escaping.
