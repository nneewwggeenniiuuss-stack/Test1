using System.ComponentModel.DataAnnotations;

namespace Test1.Models
{
    public class ChangeNameViewModel
    {
        [Required]
        [Display(Name = "New Full Name")]
        public string NewFullName { get; set; }
    }
}