using McpLayerServer.Application;
using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class BeerTools(GetBeerUseCase getBeerUseCase)
{
    [McpServerTool]
    [Description("Regresa la lista de cervezas con su nombre, precio y contenido de alcohol.")]
    public List<BeerDTO> GetBeers() => getBeerUseCase.Execute();
}

