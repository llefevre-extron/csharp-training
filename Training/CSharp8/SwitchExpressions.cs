namespace Training.CSharp8;

public class SwitchExpressions
{
    public void Example(int parameter)
    {
        // Old method.
        string result1;
        switch (parameter)
        {
            case 1:
                result1 = "1";
                break;
            case 2:
                result1 = "2";
                break;
            case 3:
                result1 = "3";
                break;
            case 4:
                result1 = "4";
                break;
            case 5:
                result1 = "5";
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(parameter), parameter, null);
        }
        Console.WriteLine(result1);

        // New method.
        string result2 = parameter switch
        {
            1 => "1",
            2 => "2",
            3 => "3",
            4 => "4",
            5 => "5",
            _ => throw new ArgumentOutOfRangeException(nameof(parameter), parameter, null)
        };
        Console.WriteLine(result2);
    }
}

// - Switch expressions provide concise, expression-based pattern matching: var r = x switch { ... }.
// - Use patterns (constants, types, relational, positional, property) with => arms.
// - Must be exhaustive; include a discard (_) or default arm to cover all cases.