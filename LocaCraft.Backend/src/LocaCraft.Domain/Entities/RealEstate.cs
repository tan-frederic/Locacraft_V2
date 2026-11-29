using LocaCraft.Domain.Bases;
using LocaCraft.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace LocaCraft.API.Entities
{
    public class RealEstate : BaseEntity
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Address { get; set; } = null!;

        [Required]
        public int PostalCode { get; set; }

        [Required]
        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public ICollection<Lease> Leases { get; set; } = new List<Lease>();
    }
}
