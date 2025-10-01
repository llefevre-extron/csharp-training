namespace Training.CSharp9;

public class LocalFunctionAttributes
{
    public void Example()
    {
        [Obsolete("Use NewMethod instead")]
        void OldMethod() => Console.WriteLine("Old!");

        OldMethod(); // warning
    }
}