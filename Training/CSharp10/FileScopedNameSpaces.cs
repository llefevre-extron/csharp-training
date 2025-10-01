namespace Training.CSharp10;

public class FileScopedNameSpaces
{
}

/*Block-scoped namespace (old method):
namespace Training.CSharp10
{
    public class FileScopedNameSpaces
    {
    }
}
*/

// - File-scoped namespaces use: namespace MyApp; at the top of the file.
// - Apply to the entire file, removing the need for braces and extra indentation.
// - Can only have one file-scoped namespace per file; additional declarations must be nested namespaces.
// - Improves readability and reduces boilerplate.