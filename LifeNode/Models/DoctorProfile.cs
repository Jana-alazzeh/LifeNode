using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LifeNode.Models
{
    public class DoctorProfile
    {
        public int Id { get; set; }

        [Required]
        public string Specialty { get; set; } // e.g., "Cardiology", "General Practitioner"

        public string? Bio { get; set; } // A brief introduction about the doctor

        [Display(Name = "Years of Experience")]
        public int YearsOfExperience { get; set; }

        public string? ProfilePictureUrl { get; set; } // URL for the doctor's photo

        // Foreign key to the main user account
        [Required]
        public string UserId { get; set; }

        [ValidateNever]
        public ApplicationUser User { get; set; }
    }
}
