namespace Training.CSharp10;

public class RecordStructs
{
    public void Example()
    {
        var p1 = new Point(1, 2);
        var p2 = new Point(1, 2);

        Console.WriteLine(p1 == p2); // True (value equality)
    }

    public record struct Point(int X, int Y);
}