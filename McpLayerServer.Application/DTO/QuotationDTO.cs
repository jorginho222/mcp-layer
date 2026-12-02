namespace McpLayerServer.Application;

public class QuotationDTO
{
    public string Code { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset QuotedAt { get; set; }
    public DateOnly ValidUntil { get; set; }
    public string VehicleMake { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string VehicleModelVersion { get; set; } = string.Empty;
    public int VehicleYear { get; set; }
    public string VehicleType { get; set; } = string.Empty;
    public decimal SumInsured { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
}
