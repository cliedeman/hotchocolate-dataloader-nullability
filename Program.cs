var builder = WebApplication.CreateBuilder(args);
builder.AddGraphQL().AddTypes();
var app = builder.Build();
app.MapGraphQL();
app.RunWithGraphQLCommands(args);

public record Book(string Title, int AuthorId);
public record Author(string Name);

[ExtendObjectType<Book>]
public static class BookExtensions
{
    public static Task<Author> GetAuthorAsync(
        [Parent] Book book,
        IAuthorByIdDataLoader authorById,
        CancellationToken cancellationToken)
        // ISSUE
        // Nullability of reference types in value of type 'System.Threading.Tasks.Task<Author?>' does not match target type 'System.Threading.Tasks.Task<Author>'
        => authorById.LoadAsync(book.AuthorId, cancellationToken);
}

namespace GettingStarted
{
    internal static class AuthorDataLoaders
    {
        [DataLoader]
        public static Task<Dictionary<int, Author>> GetAuthorByIdAsync(
            IReadOnlyList<int> authorIds,
            CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}

[QueryType]
public static class Query
{
    public static Book GetBook()
    => new Book("C# in depth.", 1);
}
