namespace Training.CSharp11;

public class RequiredMembers
{
    public void Example()
    {
        var u = new User { Username = "admin" }; // must set Username
        Console.WriteLine($"{u.Username}, {u.Role}");

        //var u2 = new User {  }; // Won't compile
    }

    class User
    {
        public required string Username { get; init; }
        public string Role { get; init; } = "User";
    }
}

// `required` needs polyfill to work (e.g. PolySharp).