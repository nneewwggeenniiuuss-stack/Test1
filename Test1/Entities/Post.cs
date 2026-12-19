using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Test1.Enums;

namespace Test1.Entities
{
    public class Post
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string UserId { get; set; }
        public string Text { get; set; }
        public UserTypeEnum DisplayTo { get; set; }
        public virtual ICollection<Comment>? Comments { get; set; }
        public bool IsCommentPublicallyVisible { get; set; } = false;
        [ForeignKey(nameof(UserId))]
        public virtual AppUser? User { get; set; }
        public bool IsAnonymous { get; set; }
        public bool DisplayQuestionaires { get; set; } = true;
    }
}
