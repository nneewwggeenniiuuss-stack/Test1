using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test1.Entities
{
    public class DailyGoals
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public AppUser? User { get; set; }
        public DateTime? LastCompletedDate { get; set; }
        public string Goal { get; set; }
    }
}
