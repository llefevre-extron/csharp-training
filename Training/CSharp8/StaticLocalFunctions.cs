#pragma warning disable CS0219 // Variable is assigned but its value is never used
namespace Training.CSharp8;

public class StaticLocalFunctions
{
    public void Example()
    {
        int result = MultiplyByTwo(5);
        Console.WriteLine(result);
        int outerVariable = 10;

        return;

        // Local helper (static enforces no capture of outer variables)
        static int MultiplyByTwo(int value)
        {
            return value * 2;

            // Won't work
            // return value * 2 * outerVariable;
        }
    }
}

// - Static local functions are local methods declared with 'static' inside another method.
// - They cannot capture outer (instance or local) variables; only use parameters and statics.
// - Useful for helper logic with no captures: improves performance and clarity.
// - Called like a normal method; defined after or before usage within the method scope.