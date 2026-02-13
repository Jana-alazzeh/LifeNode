namespace LifeNode.Models
{
   
        public class RegisterViewModel
        {
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string Role { get; set; } // Doctor or Member

            // حقول الطبيب
            public string? Specialty { get; set; }
            public string? License { get; set; }
            public IFormFile? MedicalCertificate { get; set; }


        // حقول المتبرع
        public string? BloodType { get; set; }
        }
    }

