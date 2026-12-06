using Microsoft.EntityFrameworkCore;
using SmartGate.Api.Data;
using SmartGate.Api.Data.Entities;

namespace SmartGate.Api.Services;

public record AccessDecision(bool Granted, string Reason, WhitelistPlate? Entry = null);

public class AccessService(AppDbContext db, IConfiguration config)
{
    public async Task<AccessDecision> DecideAsync(bool found, NormalizedPlate plate, double? confidence,
                                                  double? weakestChar, CancellationToken ct = default)
    {
        if (!found)
            return Deny(DecisionReasons.NotFound);

        if (!plate.IsValidFormat)
            return Deny(DecisionReasons.InvalidFormat);

        var minConfidence = config.GetValue<double?>("Access:MinConfidence");
        if (minConfidence is not null && (confidence ?? 0) < minConfidence)
            return Deny(DecisionReasons.LowConfidence);

        if (weakestChar < config.GetValue<double?>("Access:MinCharConfidence"))
            return Deny(DecisionReasons.LowConfidence);

        var entry = await db.WhitelistPlates.AsNoTracking()
            .FirstOrDefaultAsync(p => p.PlateNumber == plate.Text, ct);
        if (entry is null)
            return Deny(DecisionReasons.NotInList);

        if (!entry.IsActive)
            return Deny(DecisionReasons.Inactive, entry);

        var now = DateTime.UtcNow;
        if (!entry.HasStarted(now) || entry.HasEnded(now))
            return Deny(DecisionReasons.Expired, entry);

        return new AccessDecision(true, DecisionReasons.Granted, entry);
    }

    private static AccessDecision Deny(string reason, WhitelistPlate? entry = null) => new(false, reason, entry);
}
