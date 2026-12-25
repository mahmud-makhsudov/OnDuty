using Microsoft.EntityFrameworkCore;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<Restaurant> Restaurants { get; }
    DbSet<Manager> Managers { get; }
    DbSet<Shift> Shifts { get; }
    DbSet<ScheduleDraft> ScheduleDrafts { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
