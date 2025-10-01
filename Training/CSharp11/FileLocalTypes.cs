namespace Training.CSharp11;

public class FileLocalTypes
{
    public void Example()
    {
        Helper.SayHello(); // only visible in this file
    }
}

file class Helper
{
    public static void SayHello() => Console.WriteLine("Hi from file-local class");
}