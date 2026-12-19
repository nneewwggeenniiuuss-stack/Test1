using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test1.Entities
{
    public class Comment
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string text { get; set; }
        public string UserId { get; set; }
        public Guid PostId { get; set; }
        [ForeignKey(nameof(PostId))]
        public virtual Post? Post { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual AppUser? User { get; set; }
        public int Likes { get; set; } = 0;
        public ICollection<UserCommentLike>? UserCommentLikes { get; set; }
    }
}
