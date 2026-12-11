using Application.Common.Interfaces;

namespace Application.Identity.Entities
{
    public class User : IBaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();


        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}