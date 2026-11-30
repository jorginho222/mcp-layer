using McpLayerServer.Application;
namespace McpLayerServer.Infrastructure;

public class GetBeerRepository : IGetBeerRepository
{
    private readonly List<BeerDTO> _beers =
    [
        new() {Name = "Corona", Price = 25m, Alcohol = 1.6m},
        new() {Name = "Farruca Beer", Price = 15m, Alcohol = 3.6m},
        new() {Name = "Killme", Price = 15m, Alcohol = 5.6m},
        new() {Name = "Iguana", Price = 10m, Alcohol = 3.6m},
        new() {Name = "Palermo", Price = 200m, Alcohol = 45.6m},
    ];

    public List<BeerDTO> Get() => _beers;
}