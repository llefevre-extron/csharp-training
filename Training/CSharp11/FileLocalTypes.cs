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

// - File-local types are declared with the 'file' modifier: file class Helper { ... }.
// - Visibility limited to the declaring source file; not accessible from other files.
// - Useful for helpers/impl details without polluting the assembly’s public/internal surface.
// - Applies to classes, structs, interfaces, enums, and delegates.