namespace McpLayerServer.Application;

public class GetBeerUseCase
{
    private readonly IGetBeerRepository _repository;

    public GetBeerUseCase(IGetBeerRepository repository)
    {
        _repository = repository;
    }

    public List<BeerDTO> Execute() => _repository.Get();
}