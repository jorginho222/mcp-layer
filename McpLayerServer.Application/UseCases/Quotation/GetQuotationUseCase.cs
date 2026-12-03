namespace McpLayerServer.Application;

public class GetQuotationUseCase
{
    private readonly IGetRepository<QuotationDTO> _repository;

    public GetQuotationUseCase(IGetRepository<QuotationDTO> repository)
    {
        _repository = repository;
    }

    public List<QuotationDTO> Execute() => _repository.Get();
}
