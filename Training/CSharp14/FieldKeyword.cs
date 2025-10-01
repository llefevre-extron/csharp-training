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

// - The 'field' keyword is used in property accessors to refer to the compiler-generated backing field.
// - Enables field-like events in accessors and simple properties without manually declaring a backing field.
// - Typical usage inside get/set: set => field = value; get => return field; (works with attributes/validation).