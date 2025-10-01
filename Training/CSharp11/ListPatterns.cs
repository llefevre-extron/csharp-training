namespace Training.CSharp11;

public class ListPatterns
{
    public void Example()
    {
        string[] words = ["The", "quick", "brown", "fox", "jumps", "over", "the", "lazy", "dog"];

        // Reference last element
        Console.WriteLine(words[^1]);

        // Reference second-to-last element
        Console.WriteLine(words[^2]);

        // Use slice to match elements
        int[] numbers = [1, 2, 3];
        bool endsWith3 = numbers is [.., 3];                   // True
        bool startsWith1 = numbers is [1, ..];                 // True
        bool starts1Ends3OrGreater = numbers is [1, .., >= 3]; // True
        bool endsWith4 = numbers is [.., 4];                   // False
    }
}

// - List patterns match sequences/arrays by shape and values: [1, 2, 3], [.., 10], [1, .., >= 5].
// - Use slice '..' to skip any number of elements.
// - Combine with other patterns (constants, relational, logical) inside elements.
// - Works in is and switch expressions/statements; enables concise sequence checks/extraction.