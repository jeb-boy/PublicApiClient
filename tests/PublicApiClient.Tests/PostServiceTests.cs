using System.Net;
using System.Text;
using PublicApiClient.Services;

namespace PublicApiClient.Tests;

public class PostServiceTests
{
    [Fact]
    public async Task Success_ReturnsTypedPost()
    {
        var service = Create(HttpStatusCode.OK, """{"userId":1,"id":1,"title":"hello","body":"world"}""");
        var post = await service.GetPostAsync(1);
        Assert.Equal(1, post.Id);
        Assert.Equal("hello", post.Title);
    }

    [Fact]
    public async Task Failure404_ThrowsApiError()
    {
        var error = await Assert.ThrowsAsync<PostApiException>(() => Create(HttpStatusCode.NotFound, "").GetPostAsync(999));
        Assert.Contains("404", error.Message);
    }

    [Fact]
    public async Task FailureCancellation_PropagatesCancellation()
    {
        var handler = new FakeHandler((_, _) => throw new OperationCanceledException());
        var service = new PostService(new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") });
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.GetPostAsync(1));
    }

    [Fact]
    public async Task FailureMalformedJson_ThrowsApiError()
    {
        var error = await Assert.ThrowsAsync<PostApiException>(() => Create(HttpStatusCode.OK, "{bad json").GetPostAsync(1));
        Assert.Contains("malformed JSON", error.Message);
    }

    [Fact]
    public async Task FailureInvalidDto_IsRejected()
    {
        var error = await Assert.ThrowsAsync<PostApiException>(() =>
            Create(HttpStatusCode.OK, """{"userId":0,"id":1,"title":" ","body":"body"}""").GetPostAsync(1));
        Assert.Contains("invalid", error.Message);
    }

    private static PostService Create(HttpStatusCode status, string body)
    {
        var handler = new FakeHandler((_, _) => Task.FromResult(new HttpResponseMessage(status)
        { Content = new StringContent(body, Encoding.UTF8, "application/json") }));
        return new PostService(new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") });
    }

    private sealed class FakeHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
            => send(request, token);
    }
}
