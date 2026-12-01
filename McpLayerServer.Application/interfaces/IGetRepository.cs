namespace McpLayerServer.Application;

public interface IGetRepository<T>
{
    List<T> Get();
}
