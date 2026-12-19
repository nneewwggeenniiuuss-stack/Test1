using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test1.Entities
{
    public class Questionaire
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Question { get; set; }
        public string Answer { get; set; }
        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual AppUser? User { get; set; }

    }
}
