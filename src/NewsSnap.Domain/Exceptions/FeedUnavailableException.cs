namespace NewsSnap.Domain.Exceptions;

public sealed class FeedUnavailableException : Exception
{
    public FeedUnavailableException(string message)
        : base(message)
    {
    }
}