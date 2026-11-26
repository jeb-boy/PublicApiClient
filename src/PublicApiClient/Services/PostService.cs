using System.Net;
using System.Text.Json;
using PublicApiClient.Models;

namespace PublicApiClient.Services;

public sealed class PostService(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<PostDto> GetPostAsync(int postId, CancellationToken cancellationToken = default)
    {
        if (postId <= 0) throw new ArgumentOutOfRangeException(nameof(postId), "Post ID must be greater than zero.");

        HttpResponseMessage response;
        try { response = await httpClient.GetAsync($"posts/{postId}", cancellationToken); }
        catch (OperationCanceledException) { throw; }
        catch (HttpRequestException ex) { throw new PostApiException("Could not connect to the public API.", ex); }

        using (response)
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new PostApiException($"Post {postId} was not found (HTTP 404).");
            if (!response.IsSuccessStatusCode)
                throw new PostApiException($"API returned HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).");

            try
            {
                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                var post = await JsonSerializer.DeserializeAsync<PostDto>(stream, JsonOptions, cancellationToken);
                if (post is null || post.Id <= 0 || post.UserId <= 0 ||
                    string.IsNullOrWhiteSpace(post.Title) || string.IsNullOrWhiteSpace(post.Body))
                    throw new PostApiException("The API returned incomplete or invalid post data.");
                return post;
            }
            catch (JsonException ex) { throw new PostApiException("The API returned malformed JSON.", ex); }
        }
    }
}
