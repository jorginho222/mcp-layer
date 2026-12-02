namespace McpLayerServer.Application;

public class AddProductUseCase
{
    private readonly ISaveRepository<ProductDTO> _repository;

    public AddProductUseCase(ISaveRepository<ProductDTO> repository)
    {
        _repository = repository;
    }

    public Task Execute(ProductDTO product) => _repository.Save(product);
}
