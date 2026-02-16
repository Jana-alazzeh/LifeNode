using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation; //  <-- أضف هذا السطر

namespace LifeNode.Models
{
    public class MedicalDevice
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the device name.")]
        public string DeviceName { get; set; }

        [Required(ErrorMessage = "Please provide a description.")]
        public string Description { get; set; }

        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Please select the condition.")]
        public string Status { get; set; }

        [Required(ErrorMessage = "Please select the device type.")]
        public string DeviceType { get; set; }

        [Required(ErrorMessage = "Please enter the location.")]
        public string Location { get; set; }

        public DateTime PostedDate { get; set; }

        public string? OwnerId { get; set; }

        //  ▼▼▼ هذا هو التعديل المطلوب ▼▼▼
        [ValidateNever]
        public ApplicationUser? Owner { get; set; }

        public bool IsApproved { get; set; }
    }
}
