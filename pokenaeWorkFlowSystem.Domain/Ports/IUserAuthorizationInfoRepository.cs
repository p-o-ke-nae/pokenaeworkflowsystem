using pokenaeworkflowsystemWorkFlowSystem.Domain.Entities;

namespace pokenaeworkflowsystemWorkFlowSystem.Domain.Ports;

public interface IUserAuthorizationInfoRepository
{
    Task<UserAuthorizationInfo?> FindByGoogleUserIdAsync(string googleUserId, CancellationToken cancellationToken = default);
}