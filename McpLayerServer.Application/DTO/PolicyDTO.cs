namespace McpLayerServer.Application;

public class PolicyDTO
{
    public string Number { get; set; } = string.Empty;
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
    public string QuotationCode { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public int PaymentOptionInstallments { get; set; }
    public decimal PaymentOptionInstallmentAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string InsuredEmail { get; set; } = string.Empty;
    public string VehicleLicensePlate { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public string VehicleMake { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string VehicleModelVersion { get; set; } = string.Empty;
    public int VehicleYear { get; set; }
    public decimal VehicleValue { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public string LocalityName { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string ZoneName { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
