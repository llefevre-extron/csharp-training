namespace Training.CSharp11;

public class ListPatterns
{
    public void Example()
    {
        string[] words = ["The", "quick", "brown", "fox", "jumps", "over", "the", "lazy", "dog"];

        // Use Index to reference the last element
        Console.WriteLine(words[^1]);

        Console.WriteLine(words[^1]);

        int[] numbers = [1, 2, 3];
        Console.WriteLine(numbers is [1, 2, 3]);  // True
        Console.WriteLine(numbers is [1, 2, 4]);  // False
        Console.WriteLine(numbers is [1, 2, 3, 4]);  // False
        Console.WriteLine(numbers is [0 or 1, <= 2, >= 3]);  // True

        string message = "aBBA";
        var result = message is ['a' or 'A', .. var s, 'a' or 'A']
            ? $"Message {message} matches; inner part is {s}."
            : $"Message {message} doesn't match.";
        Console.WriteLine(result);
    }
}