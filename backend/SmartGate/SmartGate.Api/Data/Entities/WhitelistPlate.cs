namespace SmartGate.Api.Data.Entities;

public class WhitelistPlate
{
    public int Id { get; set; }

    public string PlateNumber { get; set; } = "";

    public string? OwnerName { get; set; }

    public DateTime? ValidFrom { get; set; }

    public DateTime? ValidUntil { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public bool HasStarted(DateTime nowUtc) => ValidFrom is null || nowUtc >= ValidFrom;

    public bool HasEnded(DateTime nowUtc) => ValidUntil is not null && nowUtc > ValidUntil;
}
