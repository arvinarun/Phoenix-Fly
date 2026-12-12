using Microsoft.AspNetCore.Identity;
using PhoenixFly.Api.Models.Staff;

namespace PhoenixFly.Api.Models.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public StaffProfile? StaffProfile { get; set; }

        public bool MustChangePassword { get; set; } = false;
    }
}
