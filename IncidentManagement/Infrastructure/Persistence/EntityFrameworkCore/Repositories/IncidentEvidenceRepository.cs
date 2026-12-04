using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Repositories;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Care.Platform.IncidentManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class IncidentEvidenceRepository(AppDbContext context)
    : BaseRepository<IncidentEvidence>(context), IIncidentEvidenceRepository
{
    public async Task<IEnumerable<IncidentEvidence>> ListByIncidentIdAsNoTrackingAsync(int incidentId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<IncidentEvidence>().AsNoTracking()
            .Where(x => x.IncidentId == incidentId)
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}