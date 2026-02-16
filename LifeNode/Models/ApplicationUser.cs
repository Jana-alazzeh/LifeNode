using Microsoft.AspNetCore.Identity;

namespace LifeNode.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string? BloodType { get; set; } // للمتبرعين فقط
        public string? MedicalLicense { get; set; } // للأطباء فقط
        public string? Specialty { get; set; } // للأطباء فقط
        public bool IsApproved { get; set; } = false; // لموافقة الأدمن
    }
}
