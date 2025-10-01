namespace Training.CSharp8;

public class ReadOnlyStructMembers
{
    public void Example()
    {
        var p = new Point(3, 4);
        Console.WriteLine(p.DistanceFromOrigin());
    }
}

struct Point
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y) => (X, Y) = (x, y);

    // Marked readonly — guarantees it doesn’t modify state
    public readonly double DistanceFromOrigin() => Math.Sqrt(X * X + Y * Y);
}