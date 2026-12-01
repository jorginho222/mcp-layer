namespace McpLayerServer.Application;

public class GetPostUseCase
{
    private readonly IGetRepository<PostDto> _repository;

    public GetPostUseCase(IGetRepository<PostDto> repository)
    {
        _repository = repository;
    }

    public List<PostDto> Execute() => _repository.Get();
}
