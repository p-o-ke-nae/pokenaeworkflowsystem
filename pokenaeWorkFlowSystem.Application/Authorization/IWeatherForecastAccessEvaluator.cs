using pokenaeworkflowsystemWorkFlowSystem.Domain.Entities;

namespace pokenaeworkflowsystemWorkFlowSystem.Application.Authorization;

public interface IWeatherForecastAccessEvaluator
{
    bool CanRead(WeatherForecast weatherForecast, string? googleUserId, UserAuthorizationInfo? userAuthorizationInfo);

    bool CanManage(WeatherForecast weatherForecast, string? googleUserId, UserAuthorizationInfo? userAuthorizationInfo);
}