using LocaCraft.Domain.Bases;
using System.ComponentModel.DataAnnotations;

namespace LocaCraft.API.Entities
{
    public class User : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Username { get; set; } = null!;

        [Required, MaxLength(50), EmailAddress]
        public string Mail { get; set; } = null!;

        public UserType Type { get; set; } = UserType.USER;
    }

    public enum UserType
    {        
        ADMIN,
        REAL_ESTATE_MANAGER,
        REAL_ESTATE_OWNER,
        USER
    }
}
