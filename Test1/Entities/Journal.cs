using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test1.Entities
{
    public class Journal
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string content { get; set; }
        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual AppUser? User { get; set; }
        public DateTime entrydate { get; set; }
    }
}
