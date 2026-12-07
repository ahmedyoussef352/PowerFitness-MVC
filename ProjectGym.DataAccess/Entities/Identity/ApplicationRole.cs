using Microsoft.AspNetCore.Identity;

namespace ProjectGym.DataAccess.Entities.Identity
{
    public class ApplicationRole : IdentityRole<Guid>
    {

        public string DisplayName { get; set; } = null!;



    }
}
