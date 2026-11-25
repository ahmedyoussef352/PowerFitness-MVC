using Microsoft.EntityFrameworkCore;
using ProjectGym.DataAccess.Data.Contexts;
using ProjectGym.DataAccess.Entities;
namespace ProjectGym.DataAccess.Repositories;

public class SessionRepository(GymDbContext dbContext) : Repository<Session>(dbContext), ISessionRepository
{
    private GymDbContext _dbContext = dbContext;
    public async Task<bool> HasOverlappingSessionAsync(int trainerId, DateTime startDate, DateTime endDate, int? exculedSessionId = null, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<Session>()
            .AnyAsync(s => s.TrainerId == trainerId && !(s.EndTime <= startDate || s.StartTime >= endDate) && s.Id != exculedSessionId, cancellationToken);
    }

    public async Task<bool> HasUpcommingSessionsForTrainerAsync(int trainerId, DateTime utcNow, CancellationToken cancellationToken = default)
    => await _dbContext.Set<Session>()
        .AnyAsync(s => s.TrainerId == trainerId && s.EndTime >= utcNow, cancellationToken);
}
