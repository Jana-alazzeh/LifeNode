using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LifeNode.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace LifeNode.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Chat/Room/{consultationId}
        public async Task<IActionResult> Room(int consultationId)
        {
            var currentUserId = _userManager.GetUserId(User);

            // 1. جلب المحادثة مع كل الرسائل السابقة ومعلومات المريض والطبيب
            var consultation = await _context.ConsultationRequests
                .Include(cr => cr.Patient)
                .Include(cr => cr.Doctor)
                .Include(cr => cr.ChatMessages.OrderBy(m => m.Timestamp)) // جلب الرسائل مرتبة
                    .ThenInclude(m => m.Sender) // جلب معلومات مرسل كل رسالة
                .FirstOrDefaultAsync(cr => cr.Id == consultationId);

            if (consultation == null)
            {
                return NotFound("Consultation not found.");
            }

            // 2. التحقق من أن المستخدم الحالي هو إما المريض أو الطبيب في هذه المحادثة
            if (consultation.PatientId != currentUserId && consultation.DoctorId != currentUserId)
            {
                return Forbid("You do not have access to this chat.");
            }

            // 3. التحقق من أن الطبيب قد وافق على المحادثة
            if (consultation.Status != RequestStatus.Approved)
            {
                return Forbid("This consultation has not been approved yet.");
            }

            // 4. تمرير بيانات المحادثة إلى الـ View
            return View(consultation);
        }
    }
}
