using System.ComponentModel.DataAnnotations;
using Test1.Enums;

namespace Test1.Models
{
    public class UserTypeRequestCreateViewModel
    {
        [Required]
        [Display(Name = "Requested Role")]
        public UserTypeEnum RequestedType { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "The description must be between {2} and {1} characters long.", MinimumLength = 20)]
        [Display(Name = "Reason for Request")]
        public string Description { get; set; }

        [Display(Name = "Supporting Document (e.g., Certificate, ID)")]
        public IFormFile? SupportingDocument { get; set; }
    }
}