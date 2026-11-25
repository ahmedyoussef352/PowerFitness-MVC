using ProjectGym.DataAccess.Entities;

namespace ProjectGym.DataAccess.Repositories;

public interface ISessionRepository : IRepository<Session>
{
    Task<bool> HasUpcommingSessionsForTrainerAsync(int trainerId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<bool> HasOverlappingSessionAsync(int trainerId, DateTime startDate, DateTime endDate, int? exculedSessionId = null, CancellationToken cancellationToken = default);
}
