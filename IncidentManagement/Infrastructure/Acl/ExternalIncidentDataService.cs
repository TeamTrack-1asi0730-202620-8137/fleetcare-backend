using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.FleetManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Application.Internal.OutboundServices;
using Fleet.Care.Platform.InspectionManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Care.Platform.IncidentManagement.Infrastructure.Acl;

/// <summary>
///     Read-only adapter over the tables of other bounded contexts in the shared database.
/// </summary>
public class ExternalIncidentDataService(AppDbContext context) : IExternalIncidentDataService
{
    public async Task<int?> FetchVehicleFleetIdAsync(int vehicleId, CancellationToken cancellationToken = default)
    {
        return await context.Set<Vehicle>().AsNoTracking()
            .Where(v => v.Id == vehicleId)
            .Select(v => (int?)v.FleetId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<int>> FetchVehicleIdsByFleetAsync(int fleetId,
        CancellationToken cancellationToken = default)
    {
        return await context.Set<Vehicle>().AsNoTracking()
            .Where(v => v.FleetId == fleetId)
            .Select(v => v.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsIncidentTypeAsync(int incidentTypeId,
        CancellationToken cancellationToken = default)
    {
        return await context.Set<IncidentType>().AsNoTracking()
            .AnyAsync(t => t.Id == incidentTypeId, cancellationToken);
    }

    public async Task<bool> InspectionBelongsToVehicleAsync(int inspectionId, int vehicleId,
        CancellationToken cancellationToken = default)
    {
        return await context.Set<Inspection>().AsNoTracking()
            .AnyAsync(i => i.Id == inspectionId && i.VehicleId == vehicleId, cancellationToken);
    }
}