using pokenaeworkflowsystemWorkFlowSystem.Domain.Entities;
using pokenaeworkflowsystemWorkFlowSystem.Infrastructure.Data.Models;

namespace pokenaeworkflowsystemWorkFlowSystem.Infrastructure.Mappers;

public static class PersistedUserAuthorizationInfoMapper
{
    public static UserAuthorizationInfo ToDomainEntity(this PersistedUserAuthorizationInfo persisted)
    {
        return UserAuthorizationInfo.Restore(
            persisted.GoogleUserId,
            persisted.Role,
            persisted.Permissions.Select(permission => permission.Permission));
    }
}