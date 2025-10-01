namespace Training.CSharp8;

public class StaticLocalFunctions
{
    public void Example()
    {
        int result = MultiplyByTwo(5);
        Console.WriteLine(result);

        return;

        // Local helper (static enforces no capture of outer variables)
        static int MultiplyByTwo(int value)
        {
            return value * 2;
        }
    }
}