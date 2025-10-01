namespace Training.CSharp10;

public class ConstStringInterpolation
{
    public void Example()
    {
        const string APP = "MyApp";
        const string MAJOR = "1";
        const string MINOR = "0";
        const string VERSION = $"{APP}: v{MAJOR}.{MINOR}";

        Console.WriteLine(VERSION);
    }
}
