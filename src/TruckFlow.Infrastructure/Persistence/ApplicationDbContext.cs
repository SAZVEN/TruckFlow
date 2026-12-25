using Microsoft.EntityFrameworkCore;
using TruckFlow.Domain.Drivers;
using TruckFlow.Domain.Loads;
using TruckFlow.Domain.Offers;
using TruckFlow.Domain.Trips;
using TruckFlow.Domain.Vehicles;

namespace TruckFlow.Infrastructure.Persistence;

public sealed class ApplicationDbContext
    : DbContext
{
    public DbSet<VehicleType> VehicleTypes =>
    Set<VehicleType>();
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {

    }
    public DbSet<Load> Loads => Set<Load>();

    public DbSet<DriverProfile> DriverProfiles =>
        Set<DriverProfile>();

    public DbSet<Vehicle> Vehicles =>
        Set<Vehicle>();

    public DbSet<Offer> Offers =>
        Set<Offer>();

    public DbSet<Trip> Trips =>
        Set<Trip>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}