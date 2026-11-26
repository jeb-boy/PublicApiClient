using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PublicApiClient.Services;

using var host = Host.CreateDefaultBuilder(args).ConfigureServices(services =>
{
    services.AddHttpClient<PostService>(client =>
    {
        client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
        client.Timeout = TimeSpan.FromSeconds(10);
        client.DefaultRequestHeaders.Add("Accept", "application/json");
    });
}).Build();

var service = host.Services.GetRequiredService<PostService>();
Console.WriteLine("PUBLIC API CLIENT - JSONPlaceholder");
Console.WriteLine("----------------------------------");

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(12));
try
{
    var post = await service.GetPostAsync(1, cts.Token);
    Console.WriteLine("Request successful!");
    Console.WriteLine($"Post ID : {post.Id}");
    Console.WriteLine($"User ID : {post.UserId}");
    Console.WriteLine($"Title   : {post.Title}");
    Console.WriteLine($"Body    : {post.Body}");
}
catch (OperationCanceledException) { Console.WriteLine("Request cancelled or timed out. Please try again."); }
catch (PostApiException ex) { Console.WriteLine($"API error: {ex.Message}"); }
catch (Exception ex) { Console.WriteLine($"Unexpected error: {ex.Message}"); }
