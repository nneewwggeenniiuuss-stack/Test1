using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Test1.Enums;

namespace Test1.Entities
{
    public class UserTypeRequest
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public UserTypeEnum RequestedType { get; set; }
        public string Description { get; set; }
        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public AppUser User { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public string? SupportingDocumentPath { get; set; }
    }
}
