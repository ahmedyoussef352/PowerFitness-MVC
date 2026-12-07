using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjectGym.DataAccess.Entities;
using ProjectGym.DataAccess.Entities.Identity;

namespace ProjectGym.DataAccess.Data.Contexts;

public class GymDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public GymDbContext(DbContextOptions options)
        : base(options) { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);


    }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> GymUsers { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<MemberShip> MemberShip { get; set; }
    public DbSet<HealthRecord> HealthRecords { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Member> Members { get; set; }

}
