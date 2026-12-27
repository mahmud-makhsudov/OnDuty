using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnDuty.Application.Interfaces;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;
using OnDuty.Persistence.Users;

namespace OnDuty.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityUserContext<AppUser, Guid>(options), IAppDbContext
{
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();

    public DbSet<Manager> Managers => Set<Manager>();

    public DbSet<Shift> Shifts => Set<Shift>();

    public DbSet<ScheduleDraft> ScheduleDrafts => Set<ScheduleDraft>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
