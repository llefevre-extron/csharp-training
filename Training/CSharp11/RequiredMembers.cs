using System.Diagnostics.CodeAnalysis;
// ReSharper disable ConvertToPrimaryConstructor

namespace Training.CSharp11;

public class RequiredMembers
{
    public void Example()
    {
        // Required field and property is set.
        var u = new User { Id = 1, Username = "admin" }; // must set Username
        Console.WriteLine($"{u.Id}, {u.Username}, {u.Role}");

        // Won't compile as required property/fields are not set
        //var u2 = new User {};

        // Removing the SetsRequiredMembers attribute will cause an error here.
        var ou = new OtherUser("");
    }

    private class User
    {
        // Required field.
        public required int Id;

        // Required property.
        public required string Username { get; init; }

        // Non-required property
        public string Role { get; init; } = "User";
    }

    private class OtherUser
    {
        public required string Name { get; init; }
        public string Role { get; init; } = "User";

        // As name is set by the constructor, use SetsRequiredMembers to avoid error.
        [SetsRequiredMembers]
        public OtherUser(string name)
        {
            Name = name; // satisfies the required member
        }
    }
}

// - Required members use the 'required' modifier to enforce initialization.
// - Must be set by initializers or constructors; otherwise compile-time error.
// - Supports fields and properties in classes/structs/records; works with init/set accessors.
// - Ensure required data is non-null at creation.
// - Constructors can satisfy requirements; [SetsRequiredMembers] marks ctors that do so.
// - `required` needs polyfill to work (e.g. PolySharp).