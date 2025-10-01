// ReSharper disable ConditionIsAlwaysTrueOrFalse
namespace Training.CSharp9;

public class PatternMatching
{
    public void Example()
    {
        Console.WriteLine(Classify(-5));
        Console.WriteLine(Classify(0));
        Console.WriteLine(Classify(7));
    }

    static string Classify(int number) => number switch
    {
        < 0 => "Negative",
        0 => "Zero",
        > 0 and < 10 => "Small positive",
        not 0 => "Non-zero"
    };

    // Example 1: Relational patterns
    public void RelationalPatterns()
    {
        int score = 85;

        string grade = score switch
        {
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 60 => "D",
            _ => "F"
        };

        Console.WriteLine(grade);
    }

    // Example 2: Logical patterns (and, or, not)
    public void LogicalPatterns()
    {
        char letter = 'E';
        bool isVowel = letter is 'A' or 'E' or 'I' or 'O' or 'U';
        Console.WriteLine(isVowel);

        int age = 25;
        if (age is >= 18 and < 65)
            Console.WriteLine("Working age");

        object obj = "Hello";
        if (obj is not null)
            Console.WriteLine("Not null");
    }

    // Example 3: Parenthesized patterns (grouping/precedence)
    public void ParenthesizedPatterns()
    {
        int n = 15;
        bool inRanges = n is (>= 10 and <= 20) or (>= 30 and <= 40);
        Console.WriteLine(inRanges);
    }

    // Example 4: Simplified type patterns
    public void SimplifiedTypePatterns()
    {
        object obj = 42;

        if (obj is int)
            Console.WriteLine("It's an int");

        string type = obj switch
        {
            int => "Integer",
            string => "String",
            _ => "Other"
        };
        Console.WriteLine(type);
    }

    // Example 5: Enhanced property patterns
    public void EnhancedPropertyPatterns()
    {
        var person = new Person("Alice", 28, "Boston");

        string category = person switch
        {
            { Age: < 13 } => "Child",
            { Age: >= 13 and < 20 } => "Teen",
            { Age: >= 20 and < 65, City: "Boston" or "NYC" } => "Working adult in major city",
            { Age: >= 65 } => "Senior",
            _ => "Unknown"
        };
        Console.WriteLine(category);

        if (person is { Age: >= 18 and < 30, City: not null })
            Console.WriteLine("Young adult with a city");
    }

    private record Person(string Name, int Age, string City);
}

// - Pattern matching lets you test shape and extract data: is, switch expressions/statements.
// - Patterns include type, constant, relational, logical (and/or/not), property, positional, and var.
// - Combine with when guards for extra conditions; first matching pattern applies.
// - Deconstruct with positional patterns and bind variables: case Point(var x, > 0).
// - Enables concise, null-safe, and expressive branching over complex data.