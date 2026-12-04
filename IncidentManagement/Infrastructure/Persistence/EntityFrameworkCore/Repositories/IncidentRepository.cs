using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.ValueObjects;
using Fleet.Care.Platform.IncidentManagement.Domain.Repositories;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Care.Platform.IncidentManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class IncidentRepository(AppDbContext context) : BaseRepository<Incident>(context), IIncidentRepository
{
    public async Task<IEnumerable<Incident>> ListFilteredAsNoTrackingAsync(int? VehicleId, int? ReportedByUserId,
        string? Status, int? SourceInspectionId, IReadOnlyCollection<int>? vehicleIds, CancellationToken cancellationToken = default)
    {
        var query = Scoped(vehicleIds);
        if (VehicleId.HasValue) query = query.Where(x => x.VehicleId == VehicleId.Value);
        if (ReportedByUserId.HasValue) query = query.Where(x => x.ReportedByUserId == ReportedByUserId.Value);
        if (!string.IsNullOrWhiteSpace(Status)) query = query.Where(x => x.Status == Status);
        if (SourceInspectionId.HasValue) query = query.Where(x => x.SourceInspectionId == SourceInspectionId.Value);
        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Incident>> ListActiveAsNoTrackingAsync(IReadOnlyCollection<int>? vehicleIds,
        CancellationToken cancellationToken = default)
    {
        return await  Scoped(vehicleIds).Where(x => x.Status != IncidentStatus.Resolved)
            .OrderByDescending(x => x.ReportedAt)
            .ToListAsync(cancellationToken);
    }
    
    private IQueryable<Incident> Scoped(IReadOnlyCollection<int>? vehicleIds)
    {
        var query = Context.Set<Incident>().AsNoTracking().AsQueryable();
        return vehicleIds is null ? query : query.Where(x => vehicleIds.Contains(x.VehicleId));
    }
}