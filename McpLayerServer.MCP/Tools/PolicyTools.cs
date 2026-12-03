using McpLayerServer.Application;
using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
internal class PolicyTools(GetPolicyUseCase getPolicyUseCase)
{
    [McpServerTool(ReadOnly = true)]
    [Description("Regresa la lista de pólizas de seguros de vehículos, de la más nueva a la más antigua, " +
        "con su número, inicio de vigencia, fin de vigencia (día siguiente al último día cubierto), " +
        "código de la cotización de origen, plan (CIVIL_LIABILITY: responsabilidad civil, " +
        "THIRD_PARTY_EXTENDED: responsabilidad civil y robo, " +
        "FULL_COVERAGE: responsabilidad civil, robo y daños), " +
        "cantidad de cuotas e importe de la cuota en dólares (USD; la primera cuota puede diferir en centavos), " +
        "medio de pago (CARD: tarjeta, CBU: débito en cuenta bancaria), email del asegurado, " +
        "patente, tipo (CAR: auto, MOTORCYCLE: moto, SUV, PICKUP, VAN: utilitario, TRUCK: camión, BUS: ómnibus), " +
        "marca, modelo, versión, año y valor en dólares (USD) del vehículo, " +
        "código postal, localidad, provincia, zona y fecha de emisión.")
    ]
    public List<PolicyDTO> GetPolicies() => getPolicyUseCase.Execute();
}
