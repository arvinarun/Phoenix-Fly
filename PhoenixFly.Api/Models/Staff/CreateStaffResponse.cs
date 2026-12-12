
namespace PhoenixFly.Api.Models.Staff
{
    public class CreateStaffResponse
    {
        public Guid UserId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string TemporaryPassword { get; set; } = string.Empty;
    }
}
