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
}