using ProjectGym.BusinessLogic.ViewModel.Home;

namespace ProjectGym.BusinessLogic.Mapping;

public static class DashboardMappingExtensions
{
    public static HomeDashboardViewModel ToHomeDashboardViewModel(
        int totalMembers,
        int activeMembers,
        int trainers,
        int upcomingSessions,
        int ongoingSessions,
        int completedSessions)
    {
        return new HomeDashboardViewModel
        {
            TotalMembers = totalMembers,
            ActiveMembers = activeMembers,
            Trainers = trainers,
            UpcomingSessions = upcomingSessions,
            OngoingSessions = ongoingSessions,
            CompletedSessions = completedSessions
        };
    }
}
