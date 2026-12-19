using System.Collections.Generic;
using Test1.Entities;

namespace Test1.Models
{
    public class ProfileViewModel
    {
        public AppUser CurrentUser { get; set; }
        public List<Post> Posts { get; set; }
        public int QuestionnaireCount { get; set; }
        public int JournalCount { get; set; }
        public int CommentCount { get; set; }

        public int PostCount => Posts?.Count ?? 0;
    }
}