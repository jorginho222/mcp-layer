using McpLayerServer.Application;
using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class QuotationTools(GetQuotationUseCase getQuotationUseCase)
{
    [McpServerTool(ReadOnly = true)]
    [Description("Regresa la lista de cotizaciones de seguros de vehículos, " +
        "con su código, estado (QUOTED: vigente, ACCEPTED: se creó una póliza, " + 
        "EXPIRED: vencida), fecha de cotización, fecha de validez, " +
        "marca, modelo, versión, año y tipo del vehículo (CAR: auto, MOTORCYCLE: moto, " +
        "SUV, PICKUP, VAN: utilitario, TRUCK: camión, BUS: ómnibus), suma asegurada en dólares (USD), " +
        "código postal, localidad, provincia y zona.")
    ]
    public List<QuotationDTO> GetQuotations() => getQuotationUseCase.Execute();
}
