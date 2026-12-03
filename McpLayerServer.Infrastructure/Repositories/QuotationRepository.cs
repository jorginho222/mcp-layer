using System.Text.Json;
using McpLayerServer.Application;
namespace McpLayerServer.Infrastructure;

public class QuotationRepository : IGetRepository<QuotationDTO>
{
    private const string QuotationsUrl = "http://localhost:8080/api/v1/quotations/all";

    private readonly HttpClient _httpClient;

    public QuotationRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public List<QuotationDTO> Get()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, QuotationsUrl);
        using var response = _httpClient.Send(request);
        response.EnsureSuccessStatusCode();

        using var stream = response.Content.ReadAsStream();
        return JsonSerializer.Deserialize<List<QuotationDTO>>(stream, JsonSerializerOptions.Web) ?? [];
    }
}
