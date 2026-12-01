using System.Text.Json;
using McpLayerServer.Application;
namespace McpLayerServer.Infrastructure;

public class PostRepository : IGetRepository<PostDto>
{
    private const string PostsUrl = "https://jsonplaceholder.typicode.com/posts";

    private readonly HttpClient _httpClient;

    public PostRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public List<PostDto> Get()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, PostsUrl);
        using var response = _httpClient.Send(request);
        response.EnsureSuccessStatusCode();

        using var stream = response.Content.ReadAsStream();
        return JsonSerializer.Deserialize<List<PostDto>>(stream, JsonSerializerOptions.Web) ?? [];
    }
}
