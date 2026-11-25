using Gymy.BusinessLogic.Common;
using Microsoft.Extensions.Logging;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.BusinessLogic.Mapping;
using ProjectGym.BusinessLogic.ViewModel.Home;
using ProjectGym.DataAccess.Repositories;

namespace ProjectGym.BusinessLogic.Servies.Dashboard
{
    public class DashboardService(
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock,
        ILogger<DashboardService> logger) : IDashboardService
    {
        public async Task<Result<HomeDashboardViewModel>> GetHomePageStatistics(
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Getting home page dashboard statistics");

            var utcNow = clock.UtcNow;
            var dateTimeOnly = DateOnly.FromDateTime(utcNow);

            try
            {
                var totalMembers = await unitOfWork.Members.CountAsync(
                    cancellationToken: cancellationToken);

                var activeMembers = await unitOfWork.Members.CountAsync(
                    cancellationToken: cancellationToken,
                    predicate: c => c.MemberShips.Any(ms =>
                        ms.StartDate <= dateTimeOnly &&
                        ms.EndDate >= dateTimeOnly));

                var trainers = await unitOfWork.Trainers.CountAsync(
                    cancellationToken: cancellationToken);

                var upcomingSessions = await unitOfWork.Sessions.CountAsync(
                    predicate: s => s.StartTime > utcNow,
                    cancellationToken: cancellationToken);

                var ongoingSessions = await unitOfWork.Sessions.CountAsync(
                    predicate: s =>
                        s.StartTime <= utcNow &&
                        s.EndTime >= utcNow,
                    cancellationToken: cancellationToken);

                var completedSessions = await unitOfWork.Sessions.CountAsync(
                    predicate: s => s.EndTime < utcNow,
                    cancellationToken: cancellationToken);

                var model = DashboardMappingExtensions.ToHomeDashboardViewModel(
                    totalMembers: totalMembers,
                    activeMembers: activeMembers,
                    trainers: trainers,
                    upcomingSessions: upcomingSessions,
                    ongoingSessions: ongoingSessions,
                    completedSessions: completedSessions);

                logger.LogInformation(
                    "Dashboard statistics loaded successfully. " +
                    "TotalMembers: {TotalMembers}, " +
                    "ActiveMembers: {ActiveMembers}, " +
                    "Trainers: {Trainers}, " +
                    "UpcomingSessions: {UpcomingSessions}, " +
                    "OngoingSessions: {OngoingSessions}, " +
                    "CompletedSessions: {CompletedSessions}",
                    model.TotalMembers,
                    model.ActiveMembers,
                    model.Trainers,
                    model.UpcomingSessions,
                    model.OngoingSessions,
                    model.CompletedSessions);

                return Result<HomeDashboardViewModel>.Success(model);
            }
            catch (OperationCanceledException)
            {
                logger.LogWarning("Loading dashboard statistics was cancelled");
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "An error occurred while loading home page dashboard statistics");

                return Result<HomeDashboardViewModel>.Failure(
                    $"Failed to load home page statistics: {ex.Message}");
            }
        }
    }
}
