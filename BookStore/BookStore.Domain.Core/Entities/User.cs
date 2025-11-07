using BookStore.Domain.Core.Enums;

namespace BookStore.Domain.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public RoleEnum Role { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
