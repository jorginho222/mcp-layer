namespace McpLayerServer.Application;

public class GetPolicyUseCase
{
    private readonly IGetRepository<PolicyDTO> _repository;

    public GetPolicyUseCase(IGetRepository<PolicyDTO> repository)
    {
        _repository = repository;
    }

    public List<PolicyDTO> Execute() => _repository.Get();
}
