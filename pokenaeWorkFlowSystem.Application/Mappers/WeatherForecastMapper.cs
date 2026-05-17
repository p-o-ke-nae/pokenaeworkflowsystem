using pokenaeworkflowsystemWorkFlowSystem.Application.DTOs;
using pokenaeworkflowsystemWorkFlowSystem.Domain.Entities;

namespace pokenaeworkflowsystemWorkFlowSystem.Application.Mappers;

public static class WeatherForecastMappers
{
    public static WeatherForecastResponseDto ToWeatherForecastResponseDto(this WeatherForecast entity)
    {
        return new WeatherForecastResponseDto
        {
            Id = entity.Id,
            Date = entity.Date,
            TemperatureC = entity.TemperatureC,
            TemperatureF = entity.TemperatureF,
            Summary = entity.Summary,
            IsPublic = entity.IsPublic
        };
    }
}
