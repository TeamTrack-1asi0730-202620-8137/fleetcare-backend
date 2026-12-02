using System.Globalization;
using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.FleetManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.FleetManagement.Domain.Model.Commands;
using Fleet.Care.Platform.Iam.Application.Internal.OutboundServices;
using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Commands;
using Fleet.Care.Platform.InspectionManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.InspectionManagement.Domain.Model.Commands;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Aggregates;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Commands;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public static class DatabaseSeeder
{
    private const string SeedFleetName = "Distribuciones Lima Centro";

    private static DateTimeOffset D(string value) =>
        DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);

    private static DateOnly DO(string value) =>
        DateOnly.Parse(value, CultureInfo.InvariantCulture);

    public static async Task SeedAsync(AppDbContext context, IHashingService hashingService)
    {
        // Idempotency sentinel: do not duplicate demo data.
        if (await context.Set<FleetAggregate>().AnyAsync(x => x.Name == SeedFleetName))
            return;

        // Fleet Management
        var fleetMap = new Dictionary<int, FleetAggregate>();
        var fleet1 = new FleetAggregate(new CreateFleetCommand(@"Distribuciones Lima Centro", D(@"2026-01-15T09:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<FleetAggregate>().Add(fleet1);
        fleetMap[1] = fleet1;
        var fleet2 = new FleetAggregate(new CreateFleetCommand(@"juanorosco59", D(@"2026-10-08T21:52:12.347Z"), D(@"2026-10-08T21:52:12.347Z")));
        context.Set<FleetAggregate>().Add(fleet2);
        fleetMap[2] = fleet2;
        await context.SaveChangesAsync();

        // IAM users converted from the former fake userAccounts.
        var userMap = new Dictionary<int, User>();
        var user1 = new User(
            @"carlos@fleetcare.local",
            hashingService.HashPassword(@"FleetCare123!"),
            @"Carlos",
            @"Gutiérrez",
            fleetMap[1].Id,
            @"fleet_manager");
        context.Set<User>().Add(user1);
        userMap[1] = user1;
        var user2 = new User(
            @"luis@fleetcare.local",
            hashingService.HashPassword(@"FleetCare123!"),
            @"Luis",
            @"Ramírez",
            fleetMap[1].Id,
            @"driver");
        context.Set<User>().Add(user2);
        userMap[2] = user2;
        var user3 = new User(
            @"andrei@fleetcare.local",
            hashingService.HashPassword(@"FleetCare123!"),
            @"Andrei",
            @"Pérez",
            fleetMap[1].Id,
            @"driver");
        context.Set<User>().Add(user3);
        userMap[3] = user3;
        var user4 = new User(
            @"kevin@fleetcare.local",
            hashingService.HashPassword(@"FleetCare123!"),
            @"Kevin",
            @"López",
            fleetMap[1].Id,
            @"driver");
        context.Set<User>().Add(user4);
        userMap[4] = user4;
        var user5 = new User(
            @"u202414840@upc.edu.pe",
            hashingService.HashPassword(@"123456"),
            @"Juan",
            @"Orosco",
            fleetMap[2].Id,
            @"fleet_manager");
        context.Set<User>().Add(user5);
        userMap[5] = user5;
        await context.SaveChangesAsync();

        // Administration master data.
        var driverByFormerUserId = new Dictionary<int, Driver>();
        var driver2 = new Driver(new CreateDriverCommand(
            fleetMap[1].Id, @"Luis", @"Ramírez", @"luis@fleetcare.local", true,
            D(@"2026-01-15T09:20:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Driver>().Add(driver2);
        driverByFormerUserId[2] = driver2;
        var driver3 = new Driver(new CreateDriverCommand(
            fleetMap[1].Id, @"Andrei", @"Pérez", @"andrei@fleetcare.local", true,
            D(@"2026-01-15T09:30:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Driver>().Add(driver3);
        driverByFormerUserId[3] = driver3;
        var driver4 = new Driver(new CreateDriverCommand(
            fleetMap[1].Id, @"Kevin", @"López", @"kevin@fleetcare.local", true,
            D(@"2026-01-15T09:40:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Driver>().Add(driver4);
        driverByFormerUserId[4] = driver4;
        var masterNow = D("2026-10-08T10:00:00-05:00");
        context.Set<Workshop>().Add(new Workshop(new CreateWorkshopCommand(@"Taller Central Lima", @"Referencia del prototipo", masterNow, masterNow)));
        context.Set<Workshop>().Add(new Workshop(new CreateWorkshopCommand(@"Servicio Norte", @"Referencia del prototipo", masterNow, masterNow)));
        context.Set<VehicleType>().Add(new VehicleType(new CreateVehicleTypeCommand(@"Carga ligera", @"Referencia del prototipo", masterNow, masterNow)));
        context.Set<VehicleType>().Add(new VehicleType(new CreateVehicleTypeCommand(@"Van", @"Referencia del prototipo", masterNow, masterNow)));
        context.Set<IncidentType>().Add(new IncidentType(new CreateIncidentTypeCommand(@"Falla mecánica", @"Referencia del prototipo", masterNow, masterNow)));
        context.Set<IncidentType>().Add(new IncidentType(new CreateIncidentTypeCommand(@"Neumáticos", @"Referencia del prototipo", masterNow, masterNow)));
        await context.SaveChangesAsync();

        var vehicleMap = new Dictionary<int, Vehicle>();
        var vehicle1 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"B7Q-421", @"Toyota", @"Hilux", 2022, @"8AJHA3CD0N1234501", @"available",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle1);
        vehicleMap[1] = vehicle1;
        var vehicle2 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"C4M-238", @"Hyundai", @"H100", 2021, @"KMFZBX7BLMU123502", @"requires_attention",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle2);
        vehicleMap[2] = vehicle2;
        var vehicle3 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"D9R-615", @"Kia", @"K2500", 2023, @"KNCSHX74AP1234503", @"available",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle3);
        vehicleMap[3] = vehicle3;
        var vehicle4 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"F2T-804", @"Toyota", @"Hiace", 2020, @"JTFSX22P2L1234504", @"out_of_service",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle4);
        vehicleMap[4] = vehicle4;
        var vehicle5 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"G6P-172", @"Nissan", @"NP300", 2022, @"3N6CD33B6NK123505", @"available",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle5);
        vehicleMap[5] = vehicle5;
        var vehicle6 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"H3V-590", @"JAC", @"X200", 2021, @"LJ11RABC1M1234506", @"requires_attention",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle6);
        vehicleMap[6] = vehicle6;
        var vehicle7 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"J8K-346", @"Chevrolet", @"N300", 2020, @"KL1DA69A7LB123507", @"available",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle7);
        vehicleMap[7] = vehicle7;
        var vehicle8 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"K5S-913", @"Foton", @"TM1", 2023, @"LVAV2JBB3P1234508", @"available",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle8);
        vehicleMap[8] = vehicle8;
        var vehicle9 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"L1W-257", @"Dongfeng", @"C31", 2022, @"LGWDA6A52N1234509", @"requires_attention",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle9);
        vehicleMap[9] = vehicle9;
        var vehicle10 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"M4X-681", @"Renault", @"Master", 2021, @"VF1MA0001M1234510", @"available",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle10);
        vehicleMap[10] = vehicle10;
        var vehicle11 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"N7A-435", @"Peugeot", @"Partner", 2023, @"VF3GJYHZ3P1234511", @"available",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle11);
        vehicleMap[11] = vehicle11;
        var vehicle12 = new Vehicle(new CreateVehicleCommand(
            fleetMap[1].Id, @"P2C-769", @"Maxus", @"V80", 2020, @"LSKG4BL12L1234512", @"out_of_service",
            D(@"2026-01-20T08:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<Vehicle>().Add(vehicle12);
        vehicleMap[12] = vehicle12;
        await context.SaveChangesAsync();

        // Inspection Management
        var checklistMap = new Dictionary<int, Checklist>();
        var checklist1 = new Checklist(new CreateChecklistCommand(@"Inspección preoperacional estándar", @"Checklist previo a la salida a ruta para vehículos de carga ligera.", true, D(@"2026-01-15T10:00:00-05:00")));
        context.Set<Checklist>().Add(checklist1);
        checklistMap[1] = checklist1;
        await context.SaveChangesAsync();
        var checklistItemMap = new Dictionary<int, ChecklistItem>();
        var checklistItem1 = new ChecklistItem(new CreateChecklistItemCommand(checklistMap[1].Id, @"Frenos", 1, true));
        context.Set<ChecklistItem>().Add(checklistItem1);
        checklistItemMap[1] = checklistItem1;
        var checklistItem2 = new ChecklistItem(new CreateChecklistItemCommand(checklistMap[1].Id, @"Neumáticos y presión", 2, true));
        context.Set<ChecklistItem>().Add(checklistItem2);
        checklistItemMap[2] = checklistItem2;
        var checklistItem3 = new ChecklistItem(new CreateChecklistItemCommand(checklistMap[1].Id, @"Luces y señalización", 3, true));
        context.Set<ChecklistItem>().Add(checklistItem3);
        checklistItemMap[3] = checklistItem3;
        var checklistItem4 = new ChecklistItem(new CreateChecklistItemCommand(checklistMap[1].Id, @"Niveles de fluidos", 4, true));
        context.Set<ChecklistItem>().Add(checklistItem4);
        checklistItemMap[4] = checklistItem4;
        var checklistItem5 = new ChecklistItem(new CreateChecklistItemCommand(checklistMap[1].Id, @"Carga y elementos de sujeción", 5, true));
        context.Set<ChecklistItem>().Add(checklistItem5);
        checklistItemMap[5] = checklistItem5;
        var checklistItem6 = new ChecklistItem(new CreateChecklistItemCommand(checklistMap[1].Id, @"Estado general visible", 6, true));
        context.Set<ChecklistItem>().Add(checklistItem6);
        checklistItemMap[6] = checklistItem6;
        await context.SaveChangesAsync();
        var inspectionMap = new Dictionary<int, Inspection>();
        var inspection1 = new Inspection(new CreateInspectionCommand(
            vehicleMap[1].Id, checklistMap[1].Id, driverByFormerUserId[2].Id,
            D(@"2026-10-08T06:40:00-05:00"), @"compliant", null, D(@"2026-10-08T06:40:00-05:00"), D(@"2026-10-08T06:40:00-05:00")));
        context.Set<Inspection>().Add(inspection1);
        inspectionMap[1] = inspection1;
        var inspection2 = new Inspection(new CreateInspectionCommand(
            vehicleMap[2].Id, checklistMap[1].Id, driverByFormerUserId[3].Id,
            D(@"2026-10-08T06:45:00-05:00"), @"non_compliant", @"Vibración leve al frenar.", D(@"2026-10-08T06:45:00-05:00"), D(@"2026-10-08T06:45:00-05:00")));
        context.Set<Inspection>().Add(inspection2);
        inspectionMap[2] = inspection2;
        var inspection3 = new Inspection(new CreateInspectionCommand(
            vehicleMap[3].Id, checklistMap[1].Id, driverByFormerUserId[4].Id,
            D(@"2026-10-08T06:50:00-05:00"), @"compliant", null, D(@"2026-10-08T06:50:00-05:00"), D(@"2026-10-08T06:50:00-05:00")));
        context.Set<Inspection>().Add(inspection3);
        inspectionMap[3] = inspection3;
        var inspection4 = new Inspection(new CreateInspectionCommand(
            vehicleMap[4].Id, checklistMap[1].Id, driverByFormerUserId[2].Id,
            D(@"2026-10-07T06:35:00-05:00"), @"non_compliant", @"Fuga visible de refrigerante.", D(@"2026-10-07T06:35:00-05:00"), D(@"2026-10-07T06:35:00-05:00")));
        context.Set<Inspection>().Add(inspection4);
        inspectionMap[4] = inspection4;
        var inspection5 = new Inspection(new CreateInspectionCommand(
            vehicleMap[5].Id, checklistMap[1].Id, driverByFormerUserId[3].Id,
            D(@"2026-10-07T06:42:00-05:00"), @"compliant", null, D(@"2026-10-07T06:42:00-05:00"), D(@"2026-10-07T06:42:00-05:00")));
        context.Set<Inspection>().Add(inspection5);
        inspectionMap[5] = inspection5;
        var inspection6 = new Inspection(new CreateInspectionCommand(
            vehicleMap[6].Id, checklistMap[1].Id, driverByFormerUserId[4].Id,
            D(@"2026-10-07T06:48:00-05:00"), @"non_compliant", @"Neumático delantero con desgaste irregular.", D(@"2026-10-07T06:48:00-05:00"), D(@"2026-10-07T06:48:00-05:00")));
        context.Set<Inspection>().Add(inspection6);
        inspectionMap[6] = inspection6;
        var inspection7 = new Inspection(new CreateInspectionCommand(
            vehicleMap[7].Id, checklistMap[1].Id, driverByFormerUserId[2].Id,
            D(@"2026-10-06T06:30:00-05:00"), @"compliant", null, D(@"2026-10-06T06:30:00-05:00"), D(@"2026-10-06T06:30:00-05:00")));
        context.Set<Inspection>().Add(inspection7);
        inspectionMap[7] = inspection7;
        var inspection8 = new Inspection(new CreateInspectionCommand(
            vehicleMap[9].Id, checklistMap[1].Id, driverByFormerUserId[3].Id,
            D(@"2026-10-06T06:37:00-05:00"), @"non_compliant", @"Luz posterior derecha no enciende.", D(@"2026-10-06T06:37:00-05:00"), D(@"2026-10-06T06:37:00-05:00")));
        context.Set<Inspection>().Add(inspection8);
        inspectionMap[8] = inspection8;
        var inspection9 = new Inspection(new CreateInspectionCommand(
            vehicleMap[10].Id, checklistMap[1].Id, driverByFormerUserId[4].Id,
            D(@"2026-10-05T06:39:00-05:00"), @"compliant", null, D(@"2026-10-05T06:39:00-05:00"), D(@"2026-10-05T06:39:00-05:00")));
        context.Set<Inspection>().Add(inspection9);
        inspectionMap[9] = inspection9;
        var inspection10 = new Inspection(new CreateInspectionCommand(
            vehicleMap[12].Id, checklistMap[1].Id, driverByFormerUserId[2].Id,
            D(@"2026-10-05T06:33:00-05:00"), @"non_compliant", @"Ruido anormal en el motor al ralentí.", D(@"2026-10-05T06:33:00-05:00"), D(@"2026-10-05T06:33:00-05:00")));
        context.Set<Inspection>().Add(inspection10);
        inspectionMap[10] = inspection10;
        await context.SaveChangesAsync();
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[1].Id, checklistItemMap[1].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[1].Id, checklistItemMap[2].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[1].Id, checklistItemMap[3].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[1].Id, checklistItemMap[4].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[1].Id, checklistItemMap[5].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[1].Id, checklistItemMap[6].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[2].Id, checklistItemMap[1].Id, @"non_compliant", @"Vibración leve al frenar.")));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[2].Id, checklistItemMap[2].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[2].Id, checklistItemMap[3].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[2].Id, checklistItemMap[4].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[2].Id, checklistItemMap[5].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[2].Id, checklistItemMap[6].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[3].Id, checklistItemMap[1].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[3].Id, checklistItemMap[2].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[3].Id, checklistItemMap[3].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[3].Id, checklistItemMap[4].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[3].Id, checklistItemMap[5].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[3].Id, checklistItemMap[6].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[4].Id, checklistItemMap[1].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[4].Id, checklistItemMap[2].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[4].Id, checklistItemMap[3].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[4].Id, checklistItemMap[4].Id, @"non_compliant", @"Fuga visible de refrigerante.")));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[4].Id, checklistItemMap[5].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[4].Id, checklistItemMap[6].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[5].Id, checklistItemMap[1].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[5].Id, checklistItemMap[2].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[5].Id, checklistItemMap[3].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[5].Id, checklistItemMap[4].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[5].Id, checklistItemMap[5].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[5].Id, checklistItemMap[6].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[6].Id, checklistItemMap[1].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[6].Id, checklistItemMap[2].Id, @"non_compliant", @"Neumático delantero con desgaste irregular.")));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[6].Id, checklistItemMap[3].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[6].Id, checklistItemMap[4].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[6].Id, checklistItemMap[5].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[6].Id, checklistItemMap[6].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[7].Id, checklistItemMap[1].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[7].Id, checklistItemMap[2].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[7].Id, checklistItemMap[3].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[7].Id, checklistItemMap[4].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[7].Id, checklistItemMap[5].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[7].Id, checklistItemMap[6].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[8].Id, checklistItemMap[1].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[8].Id, checklistItemMap[2].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[8].Id, checklistItemMap[3].Id, @"non_compliant", @"Luz posterior derecha no enciende.")));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[8].Id, checklistItemMap[4].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[8].Id, checklistItemMap[5].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[8].Id, checklistItemMap[6].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[9].Id, checklistItemMap[1].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[9].Id, checklistItemMap[2].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[9].Id, checklistItemMap[3].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[9].Id, checklistItemMap[4].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[9].Id, checklistItemMap[5].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[9].Id, checklistItemMap[6].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[10].Id, checklistItemMap[1].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[10].Id, checklistItemMap[2].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[10].Id, checklistItemMap[3].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[10].Id, checklistItemMap[4].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[10].Id, checklistItemMap[5].Id, @"compliant", null)));
        context.Set<InspectionResult>().Add(new InspectionResult(new CreateInspectionResultCommand(
            inspectionMap[10].Id, checklistItemMap[6].Id, @"non_compliant", @"Ruido anormal en el motor al ralentí.")));
        await context.SaveChangesAsync();
        context.Set<InspectionEvidence>().Add(new InspectionEvidence(new CreateInspectionEvidenceCommand(
            inspectionMap[2].Id, @"evidence/inspection-2.jpg", @"Evidencia de vibración/frenos", D(@"2026-10-08T10:00:00-05:00"))));
        context.Set<InspectionEvidence>().Add(new InspectionEvidence(new CreateInspectionEvidenceCommand(
            inspectionMap[4].Id, @"evidence/inspection-4.jpg", @"Evidencia de fuga de refrigerante", D(@"2026-10-08T10:00:00-05:00"))));
        context.Set<InspectionEvidence>().Add(new InspectionEvidence(new CreateInspectionEvidenceCommand(
            inspectionMap[6].Id, @"evidence/inspection-6.jpg", @"Desgaste irregular de neumático", D(@"2026-10-08T10:00:00-05:00"))));
        context.Set<InspectionEvidence>().Add(new InspectionEvidence(new CreateInspectionEvidenceCommand(
            inspectionMap[8].Id, @"evidence/inspection-8.jpg", @"Luz posterior fuera de servicio", D(@"2026-10-08T10:00:00-05:00"))));
        context.Set<InspectionEvidence>().Add(new InspectionEvidence(new CreateInspectionEvidenceCommand(
            inspectionMap[10].Id, @"evidence/inspection-10.jpg", @"Condición del motor", D(@"2026-10-08T10:00:00-05:00"))));
        await context.SaveChangesAsync();

        // Incident Management
        var incidentMap = new Dictionary<int, Incident>();
        var incident1 = new Incident(new CreateIncidentCommand(
            vehicleMap[2].Id, userMap[3].Id, inspectionMap[2].Id, @"Vibración al frenar", @"Se percibe vibración en el pedal y volante durante el frenado.",
            @"reported", -12.0875m, -77.0461m, @"Av. Javier Prado, San Isidro, Lima", D(@"2026-10-08T08:15:00-05:00"),
            null, null, D(@"2026-10-08T08:15:00-05:00"), D(@"2026-10-08T08:15:00-05:00")));
        context.Set<Incident>().Add(incident1);
        incidentMap[1] = incident1;
        var incident2 = new Incident(new CreateIncidentCommand(
            vehicleMap[4].Id, userMap[2].Id, inspectionMap[4].Id, @"Fuga de refrigerante", @"Se detectó fuga de refrigerante durante inspección previa.",
            @"under_review", -12.0464m, -77.0428m, @"Cercado de Lima, Lima", D(@"2026-10-07T07:10:00-05:00"),
            null, null, D(@"2026-10-07T07:10:00-05:00"), D(@"2026-10-07T07:10:00-05:00")));
        context.Set<Incident>().Add(incident2);
        incidentMap[2] = incident2;
        var incident3 = new Incident(new CreateIncidentCommand(
            vehicleMap[6].Id, userMap[4].Id, inspectionMap[6].Id, @"Desgaste de neumático", @"Desgaste irregular en neumático delantero izquierdo.",
            @"reported", -12.1111m, -77.0316m, @"Miraflores, Lima", D(@"2026-10-07T08:05:00-05:00"),
            null, null, D(@"2026-10-07T08:05:00-05:00"), D(@"2026-10-07T08:05:00-05:00")));
        context.Set<Incident>().Add(incident3);
        incidentMap[3] = incident3;
        var incident4 = new Incident(new CreateIncidentCommand(
            vehicleMap[9].Id, userMap[3].Id, inspectionMap[8].Id, @"Falla de luz posterior", @"Luz posterior derecha no enciende.",
            @"resolved", -12.0631m, -77.0365m, @"Jesús María, Lima", D(@"2026-10-06T07:25:00-05:00"),
            D(@"2026-10-06T15:30:00-05:00"), @"Se reemplazó foco posterior y se verificó el circuito.", D(@"2026-10-06T07:25:00-05:00"), D(@"2026-10-06T15:30:00-05:00")));
        context.Set<Incident>().Add(incident4);
        incidentMap[4] = incident4;
        var incident5 = new Incident(new CreateIncidentCommand(
            vehicleMap[12].Id, userMap[2].Id, inspectionMap[10].Id, @"Ruido anormal de motor", @"Ruido metálico intermitente al ralentí.",
            @"under_review", -12.081m, -77.082m, @"Magdalena del Mar, Lima", D(@"2026-10-05T07:00:00-05:00"),
            null, null, D(@"2026-10-05T07:00:00-05:00"), D(@"2026-10-05T07:00:00-05:00")));
        context.Set<Incident>().Add(incident5);
        incidentMap[5] = incident5;
        await context.SaveChangesAsync();
        context.Set<IncidentEvidence>().Add(new IncidentEvidence(new CreateIncidentEvidenceCommand(
            incidentMap[1].Id, @"evidence/incident-1.jpg", @"Foto del sistema de frenos", D(@"2026-10-08T10:00:00-05:00"))));
        context.Set<IncidentEvidence>().Add(new IncidentEvidence(new CreateIncidentEvidenceCommand(
            incidentMap[2].Id, @"evidence/incident-2.jpg", @"Fuga observada bajo el vehículo", D(@"2026-10-08T10:00:00-05:00"))));
        context.Set<IncidentEvidence>().Add(new IncidentEvidence(new CreateIncidentEvidenceCommand(
            incidentMap[3].Id, @"evidence/incident-3.jpg", @"Desgaste del neumático", D(@"2026-10-08T10:00:00-05:00"))));
        context.Set<IncidentEvidence>().Add(new IncidentEvidence(new CreateIncidentEvidenceCommand(
            incidentMap[4].Id, @"evidence/incident-4.jpg", @"Luz posterior", D(@"2026-10-08T10:00:00-05:00"))));
        context.Set<IncidentEvidence>().Add(new IncidentEvidence(new CreateIncidentEvidenceCommand(
            incidentMap[5].Id, @"evidence/incident-5.jpg", @"Compartimiento del motor", D(@"2026-10-08T10:00:00-05:00"))));
        await context.SaveChangesAsync();

        // Maintenance Management
        var planMap = new Dictionary<int, MaintenancePlan>();
        var plan1 = new MaintenancePlan(new CreateMaintenancePlanCommand(
            vehicleMap[1].Id, null, @"Cambio de aceite", DO(@"2026-10-20"), 50000m, @"upcoming", @"Servicio preventivo por kilometraje.",
            D(@"2026-09-01T09:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<MaintenancePlan>().Add(plan1);
        planMap[1] = plan1;
        var plan2 = new MaintenancePlan(new CreateMaintenancePlanCommand(
            vehicleMap[2].Id, incidentMap[1].Id, @"Revisión de sistema de frenos", DO(@"2026-10-10"), 62000m, @"upcoming", @"Revisar discos, pastillas y balanceo.",
            D(@"2026-09-01T09:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<MaintenancePlan>().Add(plan2);
        planMap[2] = plan2;
        var plan3 = new MaintenancePlan(new CreateMaintenancePlanCommand(
            vehicleMap[4].Id, incidentMap[2].Id, @"Revisión de sistema de refrigeración", DO(@"2026-10-07"), 88500m, @"overdue", @"Atender fuga reportada.",
            D(@"2026-09-01T09:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<MaintenancePlan>().Add(plan3);
        planMap[3] = plan3;
        var plan4 = new MaintenancePlan(new CreateMaintenancePlanCommand(
            vehicleMap[6].Id, incidentMap[3].Id, @"Rotación y cambio de neumáticos", DO(@"2026-10-12"), 56000m, @"upcoming", @"Atender desgaste irregular.",
            D(@"2026-09-01T09:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<MaintenancePlan>().Add(plan4);
        planMap[4] = plan4;
        var plan5 = new MaintenancePlan(new CreateMaintenancePlanCommand(
            vehicleMap[9].Id, incidentMap[4].Id, @"Revisión eléctrica", DO(@"2026-10-06"), 50000m, @"completed", @"Incidencia de luz posterior resuelta.",
            D(@"2026-09-01T09:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<MaintenancePlan>().Add(plan5);
        planMap[5] = plan5;
        var plan6 = new MaintenancePlan(new CreateMaintenancePlanCommand(
            vehicleMap[10].Id, null, @"Mantenimiento preventivo general", DO(@"2026-11-05"), 68000m, @"upcoming", @"Mantenimiento preventivo programado.",
            D(@"2026-09-01T09:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<MaintenancePlan>().Add(plan6);
        planMap[6] = plan6;
        var plan7 = new MaintenancePlan(new CreateMaintenancePlanCommand(
            vehicleMap[12].Id, incidentMap[5].Id, @"Diagnóstico de motor", DO(@"2026-10-06"), 94000m, @"overdue", @"Diagnóstico prioritario por ruido anormal.",
            D(@"2026-09-01T09:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<MaintenancePlan>().Add(plan7);
        planMap[7] = plan7;
        var plan8 = new MaintenancePlan(new CreateMaintenancePlanCommand(
            vehicleMap[5].Id, null, @"Cambio de filtros", DO(@"2026-09-25"), 43000m, @"completed", @"Servicio completado.",
            D(@"2026-09-01T09:00:00-05:00"), D(@"2026-10-08T10:00:00-05:00")));
        context.Set<MaintenancePlan>().Add(plan8);
        planMap[8] = plan8;
        await context.SaveChangesAsync();
        var recordMap = new Dictionary<int, MaintenanceRecord>();
        var record1 = new MaintenanceRecord(new CreateMaintenanceRecordCommand(
            planMap[5].Id, vehicleMap[9].Id, @"Revisión eléctrica", DO(@"2026-10-06"), 50120m,
            @"Se reemplazó foco posterior derecho y se verificó cableado.", 86.5m, @"Sistema operativo y luces funcionales.", D(@"2026-10-06T14:00:00-05:00")));
        context.Set<MaintenanceRecord>().Add(record1);
        recordMap[1] = record1;
        var record2 = new MaintenanceRecord(new CreateMaintenanceRecordCommand(
            planMap[8].Id, vehicleMap[5].Id, @"Cambio de filtros", DO(@"2026-09-25"), 43180m,
            @"Cambio de filtro de aceite y filtro de aire.", 245m, @"Servicio preventivo completado.", D(@"2026-09-25T14:00:00-05:00")));
        context.Set<MaintenanceRecord>().Add(record2);
        recordMap[2] = record2;
        var record3 = new MaintenanceRecord(new CreateMaintenanceRecordCommand(
            null, vehicleMap[7].Id, @"Cambio de aceite", DO(@"2026-09-15"), 71800m,
            @"Cambio de aceite de motor y revisión de niveles.", 310m, @"Sin observaciones adicionales.", D(@"2026-09-15T14:00:00-05:00")));
        context.Set<MaintenanceRecord>().Add(record3);
        recordMap[3] = record3;
        await context.SaveChangesAsync();
        context.Set<MaintenancePart>().Add(new MaintenancePart(new CreateMaintenancePartCommand(
            recordMap[1].Id, @"Foco posterior 12V", 1, 32.5m)));
        context.Set<MaintenancePart>().Add(new MaintenancePart(new CreateMaintenancePartCommand(
            recordMap[2].Id, @"Filtro de aceite", 1, 65m)));
        context.Set<MaintenancePart>().Add(new MaintenancePart(new CreateMaintenancePartCommand(
            recordMap[2].Id, @"Filtro de aire", 1, 90m)));
        context.Set<MaintenancePart>().Add(new MaintenancePart(new CreateMaintenancePartCommand(
            recordMap[3].Id, @"Aceite de motor 15W-40", 1, 185m)));
        context.Set<MaintenancePart>().Add(new MaintenancePart(new CreateMaintenancePartCommand(
            recordMap[3].Id, @"Filtro de aceite", 1, 55m)));
        await context.SaveChangesAsync();

        // Vehicle Operations
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[1].Id, userMap[2].Id, 46400m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[1].Id, userMap[2].Id, 47000m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[1].Id, userMap[2].Id, 47750m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[1].Id, userMap[2].Id, 48200m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[2].Id, userMap[3].Id, 59700m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[2].Id, userMap[3].Id, 60300m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[2].Id, userMap[3].Id, 61050m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[2].Id, userMap[3].Id, 61500m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[3].Id, userMap[4].Id, 25600m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[3].Id, userMap[4].Id, 26200m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[3].Id, userMap[4].Id, 26950m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[3].Id, userMap[4].Id, 27400m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[4].Id, userMap[2].Id, 87100m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[4].Id, userMap[2].Id, 87700m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[4].Id, userMap[2].Id, 88450m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[4].Id, userMap[2].Id, 88900m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[5].Id, userMap[3].Id, 41800m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[5].Id, userMap[3].Id, 42400m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[5].Id, userMap[3].Id, 43150m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[5].Id, userMap[3].Id, 43600m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[6].Id, userMap[4].Id, 53900m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[6].Id, userMap[4].Id, 54500m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[6].Id, userMap[4].Id, 55250m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[6].Id, userMap[4].Id, 55700m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[7].Id, userMap[2].Id, 71100m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[7].Id, userMap[2].Id, 71700m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[7].Id, userMap[2].Id, 72450m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[7].Id, userMap[2].Id, 72900m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[8].Id, userMap[3].Id, 17100m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[8].Id, userMap[3].Id, 17700m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[8].Id, userMap[3].Id, 18450m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[8].Id, userMap[3].Id, 18900m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[9].Id, userMap[4].Id, 48600m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[9].Id, userMap[4].Id, 49200m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[9].Id, userMap[4].Id, 49950m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[9].Id, userMap[4].Id, 50400m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[10].Id, userMap[2].Id, 64400m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[10].Id, userMap[2].Id, 65000m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[10].Id, userMap[2].Id, 65750m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[10].Id, userMap[2].Id, 66200m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[11].Id, userMap[3].Id, 20300m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[11].Id, userMap[3].Id, 20900m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[11].Id, userMap[3].Id, 21650m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[11].Id, userMap[3].Id, 22100m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[12].Id, userMap[4].Id, 92700m, D(@"2026-09-01T18:00:00-05:00"), D(@"2026-09-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[12].Id, userMap[4].Id, 93300m, D(@"2026-09-15T18:00:00-05:00"), D(@"2026-09-15T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[12].Id, userMap[4].Id, 94050m, D(@"2026-10-01T18:00:00-05:00"), D(@"2026-10-01T18:00:00-05:00"))));
        context.Set<MileageRecord>().Add(new MileageRecord(new CreateMileageRecordCommand(
            vehicleMap[12].Id, userMap[4].Id, 94500m, D(@"2026-10-07T18:00:00-05:00"), D(@"2026-10-07T18:00:00-05:00"))));
        await context.SaveChangesAsync();
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[1].Id, userMap[2].Id, 47150m, 39.8m, 215.2m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[1].Id, userMap[2].Id, 47650m, 42.5m, 229.7m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[1].Id, userMap[2].Id, 48110m, 38.1m, 205.9m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[2].Id, userMap[3].Id, 60450m, 41.1m, 222.4m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[2].Id, userMap[3].Id, 60950m, 43.8m, 236.9m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[2].Id, userMap[3].Id, 61410m, 39.4m, 213.1m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[3].Id, userMap[4].Id, 26350m, 42.4m, 229.6m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[3].Id, userMap[4].Id, 26850m, 45.1m, 244.1m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[3].Id, userMap[4].Id, 27310m, 40.7m, 220.3m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[4].Id, userMap[2].Id, 87850m, 38.5m, 208m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[4].Id, userMap[2].Id, 88350m, 41.2m, 222.5m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[4].Id, userMap[2].Id, 88810m, 36.8m, 198.7m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[5].Id, userMap[3].Id, 42550m, 39.8m, 215.2m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[5].Id, userMap[3].Id, 43050m, 42.5m, 229.7m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[5].Id, userMap[3].Id, 43510m, 38.1m, 205.9m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[6].Id, userMap[4].Id, 54650m, 41.1m, 222.4m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[6].Id, userMap[4].Id, 55150m, 43.8m, 236.9m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[6].Id, userMap[4].Id, 55610m, 39.4m, 213.1m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[7].Id, userMap[2].Id, 71850m, 42.4m, 229.6m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[7].Id, userMap[2].Id, 72350m, 45.1m, 244.1m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[7].Id, userMap[2].Id, 72810m, 40.7m, 220.3m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[8].Id, userMap[3].Id, 17850m, 38.5m, 208m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[8].Id, userMap[3].Id, 18350m, 41.2m, 222.5m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[8].Id, userMap[3].Id, 18810m, 36.8m, 198.7m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[9].Id, userMap[4].Id, 49350m, 39.8m, 215.2m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[9].Id, userMap[4].Id, 49850m, 42.5m, 229.7m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[9].Id, userMap[4].Id, 50310m, 38.1m, 205.9m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[10].Id, userMap[2].Id, 65150m, 41.1m, 222.4m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[10].Id, userMap[2].Id, 65650m, 43.8m, 236.9m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[10].Id, userMap[2].Id, 66110m, 39.4m, 213.1m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[11].Id, userMap[3].Id, 21050m, 42.4m, 229.6m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[11].Id, userMap[3].Id, 21550m, 45.1m, 244.1m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[11].Id, userMap[3].Id, 22010m, 40.7m, 220.3m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[12].Id, userMap[4].Id, 93450m, 38.5m, 208m,
            D(@"2026-09-18T17:30:00-05:00"), D(@"2026-09-18T17:30:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[12].Id, userMap[4].Id, 93950m, 41.2m, 222.5m,
            D(@"2026-09-29T17:40:00-05:00"), D(@"2026-09-29T17:40:00-05:00"))));
        context.Set<FuelRecord>().Add(new FuelRecord(new CreateFuelRecordCommand(
            vehicleMap[12].Id, userMap[4].Id, 94410m, 36.8m, 198.7m,
            D(@"2026-10-06T18:10:00-05:00"), D(@"2026-10-06T18:10:00-05:00"))));
        await context.SaveChangesAsync();
    }
}