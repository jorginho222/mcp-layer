namespace McpLayerServer.Application;

public interface IGetBeerRepository
{
    List<BeerDTO> Get();
}