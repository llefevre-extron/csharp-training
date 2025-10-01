namespace Training.CSharp11;

public class RawStringLiterals
{
    public void Example()
    {
        string xml = """
                     <book>
                       <title>Example</title>
                       <author>Alice</author>
                     </book>
                     """;

        Console.WriteLine(xml);
    }
}
