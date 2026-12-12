using PhoenixFly.Api.Models.Identity;

namespace PhoenixFly.Api.Models.Staff
{
    public class StaffProfile
    {
        // Also serves as the primary key
        // and foreign key to ApplicationUser.
        public Guid UserId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        // Navigation property
        public ApplicationUser User { get; set; } = null!;
    }
}
