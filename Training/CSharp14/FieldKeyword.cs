namespace Training.CSharp14;

public class FieldKeyword
{
    // Without `field` keyword (old method)
    private string _msg;
    public string Message1
    {
        get => _msg;
        set => _msg = value ?? throw new ArgumentNullException(nameof(value));
    }

    // With `field` keyword (new method)
    public string Message2
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}