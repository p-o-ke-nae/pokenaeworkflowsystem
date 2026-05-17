using Microsoft.EntityFrameworkCore;
using pokenaeworkflowsystemWorkFlowSystem.Domain.Entities;
using pokenaeworkflowsystemWorkFlowSystem.Domain.Ports;
using pokenaeworkflowsystemWorkFlowSystem.Infrastructure.Data;
using pokenaeworkflowsystemWorkFlowSystem.Infrastructure.Data.Models;
using pokenaeworkflowsystemWorkFlowSystem.Infrastructure.Mappers;

namespace pokenaeworkflowsystemWorkFlowSystem.Infrastructure.Repositories;

public class WeatherForecastRepository : IWeatherForecastRepository
{
    private readonly AppDbContext _context;

    public WeatherForecastRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<WeatherForecast?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var persisted = await _context.PersistedWeatherForecasts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return persisted?.ToDomainEntity();
    }

    public async Task<IReadOnlyList<WeatherForecast>> FindAllAsync(CancellationToken cancellationToken = default)
    {
        var persisted = await _context.PersistedWeatherForecasts
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return persisted.Select(x => x.ToDomainEntity()).ToList().AsReadOnly();
    }

    public async Task<WeatherForecast> SaveAsync(WeatherForecast weather, CancellationToken cancellationToken = default)
    {
        var persisted = weather.ToPersistedModel();

        if (persisted.Id == 0)
        {
            _context.PersistedWeatherForecasts.Add(persisted);
        }
        else
        {
            _context.PersistedWeatherForecasts.Update(persisted);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return persisted.ToDomainEntity();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var persisted = await _context.PersistedWeatherForecasts
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (persisted == null)
        {
            return false;
        }

        _context.PersistedWeatherForecasts.Remove(persisted);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
