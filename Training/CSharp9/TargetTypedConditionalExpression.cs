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
