using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test1.Entities
{
    public class UserCommentLike
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string UserId { get; set; }
        public Guid CommentId { get; set; }
        [ForeignKey(nameof(CommentId))]
        public virtual Comment? Comment { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual AppUser? User { get; set; }
    }
}
