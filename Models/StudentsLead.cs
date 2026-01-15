using InternifyWebAPI.Enum;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace InternifyWebAPI.Models
{
    public class StudentsLead
    {
        [Required(ErrorMessage = "First Name is required")]
        [StringLength(50, ErrorMessage = "First Name can't be longer than 50 characters")]
        [RegularExpression(@"^[a-zA-Z0-9]+(\s[a-zA-Z0-9]+)*$", ErrorMessage = "Special characters are not allowed, and spaces are only allowed between words")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        [StringLength(50, ErrorMessage = "Last Name can't be longer than 50 characters")]
        [RegularExpression(@"^[a-zA-Z0-9]+(\s[a-zA-Z0-9]+)*$", ErrorMessage = "Special characters are not allowed, and spaces are only allowed between words")]
        public string LastName { get; set; }

        [RegularExpression(@"^0?[6-9]\d{9}$", ErrorMessage = "Invalid Indian phone number.")]
        public string PhoneNumber { get; set; }

        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }


        [StringLength(50, ErrorMessage = "CollegeName can't be longer than 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9]+(\s[a-zA-Z0-9]+)*$", ErrorMessage = "Special characters are not allowed, and spaces are only allowed between words")]
        public string CollegeName { get; set; }

        public int Id { get; set; }

        public int ProfessionId { get; set; }

        [Required]
        public PlanType ChossedPlan { get; set; }

        public string stream { set { value = "b.tech"; } }
    }
}
