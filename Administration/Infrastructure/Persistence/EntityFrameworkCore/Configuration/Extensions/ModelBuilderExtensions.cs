using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Care.Platform.Administration.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyAdministrationConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Driver>().ToTable("drivers");
        builder.Entity<Driver>().HasKey(x => x.Id);
        builder.Entity<Driver>().Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Entity<Driver>().Property(x => x.FleetId).IsRequired();
        builder.Entity<Driver>().Property(x => x.FirstName).IsRequired().HasMaxLength(100);
        builder.Entity<Driver>().Property(x => x.LastName).IsRequired().HasMaxLength(100);
        builder.Entity<Driver>().Property(x => x.Email).IsRequired().HasMaxLength(255);
        builder.Entity<Driver>().Property(x => x.Active).IsRequired();
        builder.Entity<Driver>().Property(x => x.CreatedAt).IsRequired();
        builder.Entity<Driver>().Property(x => x.UpdatedAt).IsRequired();

        builder.Entity<Workshop>().ToTable("workshops");
        builder.Entity<Workshop>().HasKey(x => x.Id);
        builder.Entity<Workshop>().Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Entity<Workshop>().Property(x => x.Name).IsRequired().HasMaxLength(150);
        builder.Entity<Workshop>().Property(x => x.Detail).HasMaxLength(500);
        builder.Entity<Workshop>().Property(x => x.CreatedAt).IsRequired();
        builder.Entity<Workshop>().Property(x => x.UpdatedAt).IsRequired();

        builder.Entity<VehicleType>().ToTable("vehicle_types");
        builder.Entity<VehicleType>().HasKey(x => x.Id);
        builder.Entity<VehicleType>().Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Entity<VehicleType>().Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Entity<VehicleType>().Property(x => x.Detail).HasMaxLength(500);
        builder.Entity<VehicleType>().Property(x => x.CreatedAt).IsRequired();
        builder.Entity<VehicleType>().Property(x => x.UpdatedAt).IsRequired();

        builder.Entity<IncidentType>().ToTable("incident_types");
        builder.Entity<IncidentType>().HasKey(x => x.Id);
        builder.Entity<IncidentType>().Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Entity<IncidentType>().Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Entity<IncidentType>().Property(x => x.Detail).HasMaxLength(500);
        builder.Entity<IncidentType>().Property(x => x.CreatedAt).IsRequired();
        builder.Entity<IncidentType>().Property(x => x.UpdatedAt).IsRequired();
    }
}
