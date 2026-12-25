
namespace NewsSnap.Domain.Exceptions;

public sealed class DuplicateArticleException : Exception
{
    public DuplicateArticleException(string message)
        : base(message)
    {
    }
}