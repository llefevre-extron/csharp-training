namespace Training.CSharp8;

public class TargetTypedConditionalExpression
{
    public void Example()
    {
        bool pickCat = DateTime.Now.Second % 2 == 0;

        // Can be Cat or Dog; the target type is IAnimal.
        IAnimal pet = pickCat ? new Cat() : new Dog();
    }

    private interface IAnimal { }

    private class Cat : IAnimal { }

    private class Dog : IAnimal { }
}

// - The ?: operator can infer the result type from the target context (assignment, return, etc.).
// - Allows different operand types; both sides are converted to the target type.
// - Reduces need for explicit casts.
// - Follows normal overload and nullable lifting rules during type inference.