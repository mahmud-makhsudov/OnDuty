using Microsoft.EntityFrameworkCore;
using OnDuty.Application.Interfaces;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    public DbSet<Manager> Managers => Set<Manager>();

    public DbSet<Shift> Shifts => Set<Shift>();

    public DbSet<ScheduleDraft> ScheduleDrafts => Set<ScheduleDraft>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
