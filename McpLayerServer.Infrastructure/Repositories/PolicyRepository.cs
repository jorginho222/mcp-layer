using System.Text.Json;
using McpLayerServer.Application;
namespace McpLayerServer.Infrastructure;

public class PolicyRepository : IGetRepository<PolicyDTO>
{
    private const string PoliciesUrl = "http://localhost:8080/api/v1/policies/all";

    private readonly HttpClient _httpClient;

    public PolicyRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public List<PolicyDTO> Get()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, PoliciesUrl);
        using var response = _httpClient.Send(request);
        response.EnsureSuccessStatusCode();

        using var stream = response.Content.ReadAsStream();
        return JsonSerializer.Deserialize<List<PolicyDTO>>(stream, JsonSerializerOptions.Web) ?? [];
    }
}
