namespace McpLayerServer.Application;

public class GetProductUseCase
{
    private readonly IGetRepository<ProductDTO> _repository;

    public GetProductUseCase(IGetRepository<ProductDTO> repository)
    {
        _repository = repository;
    }

    public List<ProductDTO> Execute() => _repository.Get();
}
