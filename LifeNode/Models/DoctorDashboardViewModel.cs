using System.Collections.Generic;

namespace LifeNode.Models
{
    public class DoctorDashboardViewModel
    {
        public List<ConsultationRequest> PendingRequests { get; set; }
        public List<ConsultationRequest> ActiveConsultations { get; set; }
    }
}
