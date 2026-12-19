using Microsoft.AspNetCore.Identity;
using Test1.Enums;

namespace Test1.Entities
{
    public class AppUser:IdentityUser
    {
        public UserTypeEnum UserType { get; set; }
        public string FullName { get; set; }
        public virtual ICollection<Questionaire>? Questionaires { get; set; }
    }
}
