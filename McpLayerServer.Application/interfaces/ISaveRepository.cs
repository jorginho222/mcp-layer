namespace McpLayerServer.Application;

public interface ISaveRepository<T>
{
    Task Save(T entity);
}
