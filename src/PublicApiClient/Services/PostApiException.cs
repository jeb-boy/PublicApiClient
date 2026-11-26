namespace PublicApiClient.Services;
public sealed class PostApiException : Exception
{
    public PostApiException(string message) : base(message) { }
    public PostApiException(string message, Exception inner) : base(message, inner) { }
}
