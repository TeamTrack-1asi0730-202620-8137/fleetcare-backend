using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Repositories;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Fleet.Care.Platform.Administration.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class VehicleTypeRepository(AppDbContext context) : BaseRepository<VehicleType>(context), IVehicleTypeRepository
{
}
