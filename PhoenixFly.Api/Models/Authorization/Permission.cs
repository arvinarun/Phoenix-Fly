namespace PhoenixFly.Api.Models.Authorization
{
    public class Permission
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}