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