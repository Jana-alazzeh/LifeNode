using System.ComponentModel.DataAnnotations;

namespace LifeNode.Models
{
    public class ProfileViewModel
    {
        // --- معلومات أساسية لكل المستخدمين ---
        public string? UserId { get; set; }

        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        // --- معلومات خاصة بالمتبرعين بالدم ---
        [Display(Name = "Blood Type")]
        public string? BloodType { get; set; }

        // --- معلومات خاصة بالأطباء ---
        public bool IsDoctor { get; set; } = false;

        [Display(Name = "Specialty")]
        public string? Specialty { get; set; }

        [Display(Name = "Years of Experience")]
        public int? YearsOfExperience { get; set; }

        [Display(Name = "Biography")]
        public string? Bio { get; set; }

        [Display(Name = "Profile Picture")]
        public IFormFile? ProfilePictureFile { get; set; }
        public string? ProfilePictureUrl { get; set; }
    }
}
