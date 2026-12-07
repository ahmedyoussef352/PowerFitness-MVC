using Microsoft.EntityFrameworkCore;
using ProjectGym.DataAccess.Data.Contexts;
using ProjectGym.DataAccess.Data.Seeder.Model;
using ProjectGym.DataAccess.Entities;

namespace ProjectGym.DataAccess.Data.Seeder;

public static class PlanSeeder
{
    private const string SeederFileName = "plans.json";
    public static async Task SeedAsync(GymDbContext dbContext)
    {
        // check
        if (await dbContext.Plans.IgnoreQueryFilters().AnyAsync())
            return;

        var seederPlans = await SeederJsonLoader.LoadAsync<PlanSeedModel>(SeederFileName);

        if (seederPlans == null || !seederPlans.Any())
        {
            return;
        }


        var plans = seederPlans.Select(p => new Plan
        {
            DurationDays = p.DurationDays,
            IsActive = p.IsActive,
            Name = p.Name,
            Price = p.Price,
            Id = p.Id,
            Description = p.Description,
            IsDeleted = false,


        });



        await dbContext.Plans.AddRangeAsync(plans);
        await dbContext.SaveChangesAsync();

    }
}
