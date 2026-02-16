using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LifeNode.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace LifeNode.Controllers
{
    public class ConsultationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ConsultationController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. صفحة عرض قائمة الأطباء مع بحث وفلترة
        [AllowAnonymous]
        public async Task<IActionResult> Index(string specialty)
        {
            // جلب الأطباء الذين لديهم ملف شخصي مكتمل
            var doctorsQuery = _context.DoctorProfiles
                                     .Include(dp => dp.User) // لجلب معلومات المستخدم الأساسية مثل الاسم
                                     .AsQueryable();

            // فلترة حسب التخصص
            if (!string.IsNullOrEmpty(specialty))
            {
                doctorsQuery = doctorsQuery.Where(dp => dp.Specialty == specialty);
            }

            ViewBag.Specialties = await _context.DoctorProfiles
                                                .Select(dp => dp.Specialty)
                                                .Distinct()
                                                .ToListAsync();

            var doctors = await doctorsQuery.ToListAsync();
            return View(doctors);
        }

        // 2. صفحة عرض الملف الشخصي للطبيب
        [AllowAnonymous]
        public async Task<IActionResult> DoctorDetails(string id) // id here is the UserId of the doctor
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var doctorProfile = await _context.DoctorProfiles
                                            .Include(dp => dp.User)
                                            .FirstOrDefaultAsync(dp => dp.UserId == id);

            if (doctorProfile == null) return NotFound();

            return View(doctorProfile);
        }

        // 3. إرسال طلب استشارة (POST)
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestConsultation(string doctorId)
        {
            if (string.IsNullOrEmpty(doctorId)) return BadRequest();

            var patientId = _userManager.GetUserId(User);

            // التأكد من عدم وجود طلب سابق معلق أو موافق عليه
            var existingRequest = await _context.ConsultationRequests
                .FirstOrDefaultAsync(cr => cr.DoctorId == doctorId && cr.PatientId == patientId && cr.Status != RequestStatus.Rejected);

            if (existingRequest != null)
            {
                TempData["ErrorMessage"] = "You already have an active or pending consultation request with this doctor.";
                return RedirectToAction("DoctorDetails", new { id = doctorId });
            }

            var newRequest = new ConsultationRequest
            {
                PatientId = patientId,
                DoctorId = doctorId,
                Status = RequestStatus.Pending
            };

            _context.ConsultationRequests.Add(newRequest);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your consultation request has been sent successfully. You will be notified upon the doctor's approval.";
            return RedirectToAction("DoctorDetails", new { id = doctorId });
        }



        // ... (داخل كلاس ConsultationController)

        // 4. لوحة تحكم الطبيب لعرض طلبات الاستشارة
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> DoctorDashboard()
        {
            var doctorId = _userManager.GetUserId(User);

            var requests = await _context.ConsultationRequests
                                         .Where(cr => cr.DoctorId == doctorId)
                                         .Include(cr => cr.Patient) // لجلب اسم المريض
                                         .OrderByDescending(cr => cr.RequestDate)
                                         .ToListAsync();

            // تقسيم الطلبات إلى معلقة وحالية (موافق عليها)
            var viewModel = new DoctorDashboardViewModel
            {
                PendingRequests = requests.Where(r => r.Status == RequestStatus.Pending).ToList(),
                ActiveConsultations = requests.Where(r => r.Status == RequestStatus.Approved).ToList()
            };

            return View(viewModel);
        }
        // ... (داخل ConsultationController)
        // ... (داخل ConsultationController)

        [HttpPost]
        [Authorize(Roles = "Doctor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveRequest(int requestId)
        {
            var doctorId = _userManager.GetUserId(User);
            var request = await _context.ConsultationRequests
                                        .Include(r => r.Doctor) // لجلب اسم الطبيب
                                        .FirstOrDefaultAsync(cr => cr.Id == requestId && cr.DoctorId == doctorId);

            // ▼▼▼ يجب أن يكون التحقق أولاً ▼▼▼
            if (request != null)
            {
                request.Status = RequestStatus.Approved;
                request.ResponseDate = DateTime.Now;

                // ▼▼▼ ثم ننشئ الإشعار هنا في الداخل ▼▼▼
                var notification = new Notification
                {
                    UserId = request.PatientId,
                    Message = $"Your consultation request with Dr. {request.Doctor.FullName} has been approved.",
                    LinkUrl = $"/Chat/Room/{request.Id}", // الآن هذا السطر آمن 100%
                    IsRead = false,
                    CreatedDate = DateTime.Now
                };
                _context.Notifications.Add(notification);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(DoctorDashboard));
        }

        // 6. أكشن رفض الطبيب للطلب
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRequest(int requestId)
        {
            var doctorId = _userManager.GetUserId(User);
            var request = await _context.ConsultationRequests.FirstOrDefaultAsync(cr => cr.Id == requestId && cr.DoctorId == doctorId);

            if (request != null)
            {
                request.Status = RequestStatus.Rejected;
                request.ResponseDate = DateTime.Now;
                await _context.SaveChangesAsync();
                // TODO: إرسال إشعار للمريض بأن طلبه قد تم رفضه
            }

            return RedirectToAction(nameof(DoctorDashboard));
        }


        // ... (داخل ConsultationController)

        // 7. صفحة المريض لعرض طلباته ومحادثاته
        [Authorize]
public async Task<IActionResult> MyConsultations()
        {
            var patientId = _userManager.GetUserId(User);

            var myRequests = await _context.ConsultationRequests
                                           .Where(cr => cr.PatientId == patientId)
                                           .Include(cr => cr.Doctor) // لجلب اسم الطبيب
                                           .OrderByDescending(cr => cr.RequestDate)
                                           .ToListAsync();

            return View(myRequests);
        }


    }
}
