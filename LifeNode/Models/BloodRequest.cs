using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LifeNode.Models
{
    public class BloodRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Patient name is required.")]
        [Display(Name = "Patient Full Name")]
        public string PatientName { get; set; }

        [Required(ErrorMessage = "Blood type is required.")]
        [Display(Name = "Blood Type")]
        public string BloodType { get; set; } // e.g., "A+", "O-", etc.

        [Required(ErrorMessage = "Urgency level is required.")]
        [Display(Name = "Urgency")]
        public string Urgency { get; set; } // e.g., "Urgent", "Normal"

        [Required(ErrorMessage = "Hospital or location is required.")]
        [Display(Name = "Hospital or Location")]
        public string Location { get; set; } // Merged Hospital and City

        [Required(ErrorMessage = "Please specify the required units.")]
        [Range(1, 10, ErrorMessage = "Units must be between 1 and 10.")]
        [Display(Name = "Required Units")]
        public int RequiredUnits { get; set; }

        [Display(Name = "Contact Phone Number")]
        public string? PhoneNumber { get; set; } // Optional, can be requester's number

        [Display(Name = "Case Details")]
        public string? CaseDetails { get; set; } // Optional details

        public DateTime RequestDate { get; set; }

        public bool IsApproved { get; set; } = false; // For admin approval
        public bool IsFulfilled { get; set; } = false; // To mark as completed

        // Foreign Key for the user who created the request
        public string? UserId { get; set; }

        [ValidateNever]
        public ApplicationUser? User { get; set; }
    }
}
