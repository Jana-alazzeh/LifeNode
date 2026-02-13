using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LifeNode.Models
{
    public enum RequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class ConsultationRequest
    {
        public int Id { get; set; }

        // The user who sent the request
        [Required]
        public string PatientId { get; set; }
        [ValidateNever]
        public ApplicationUser Patient { get; set; }

        // The doctor who will receive the request
        [Required]
        public string DoctorId { get; set; }
        [ValidateNever]
        public ApplicationUser Doctor { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public DateTime? ResponseDate { get; set; } // When the doctor responded

        public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
    }
}
