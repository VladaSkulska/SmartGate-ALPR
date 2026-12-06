namespace SmartGate.Api.Models;

public record WhitelistRequest
{
    public string PlateNumber { get; init; } = "";
    public string? OwnerName { get; init; }

    public DateTime? ValidFrom { get; init; }
    public DateTime? ValidUntil { get; init; }

    public bool IsActive { get; init; } = true;
}
