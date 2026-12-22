using Microsoft.Extensions.DependencyInjection;
using ProjectGym.BusinessLogic.Attachment;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.BusinessLogic.Mapping;
using ProjectGym.BusinessLogic.Servies;
using ProjectGym.BusinessLogic.Servies.Dashboard;
using ProjectGym.BusinessLogic.Servies.Member;
using ProjectGym.BusinessLogic.Servies.MemberShipServ;
using ProjectGym.BusinessLogic.Servies.BookingServ;
using ProjectGym.BusinessLogic.Servies.Plan;
using ProjectGym.BusinessLogic.Servies.TrainerServ;

namespace ProjectGym.BusinessLogic;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGymBusinessLogic(this IServiceCollection services)
    {
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<IPlanService, PlanService>();
        services.AddScoped<ITrainerService, TrainerService>();
        services.AddScoped<ITrainerImportService, TrainerImportService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IMemberShipService, MemberShipService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IMemberImportService, MemberImportService>();
        services.AddScoped<IAttachmentService, AttachmentService>();
        services.AddSignalR();

        services.AddAutoMapper(conf => { },
            typeof(MemberProfile).Assembly);
        return services;
    }

}
