using Microsoft.AspNetCore.Identity;

namespace ProjectGym.DataAccess.Entities.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FullName { get; set; } = null!;

    }
}
