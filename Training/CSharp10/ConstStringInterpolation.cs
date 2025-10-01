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

// - Const string interpolation allows interpolated strings to be compile-time constants.
// - All parts must be constant expressions; no runtime data or method calls.
// - Example: const string str = $"{CONST1}-{CONST2}"; // both operands const
// - Supports constant formatting of enums/numbers; no culture-specific formatting at runtime.
// - Fails to compile if any placeholder isn’t const-evaluable.