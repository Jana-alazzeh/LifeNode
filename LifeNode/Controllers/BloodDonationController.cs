using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Make sure you have this
using LifeNode.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System.Linq;

namespace LifeNode.Controllers
{
    public class BloodDonationController : Controller
    {
        private readonly AppDbContext _context; // Assuming your DbContext is AppDbContext
        private readonly UserManager<ApplicationUser> _userManager;

        public BloodDonationController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. عرض قائمة طلبات التبرع (المعتمدة فقط) مع بحث وفلترة
        [AllowAnonymous]
        public async Task<IActionResult> Index(string searchQuery, string urgency)
        {
            var query = _context.BloodRequests
                                .Where(r => r.IsApproved && !r.IsFulfilled) // Only show approved and not fulfilled requests
                                .Include(r => r.User) // Include user data
                                .OrderByDescending(r => r.RequestDate);

            // Filter by Search Query (City or Hospital)
            if (!string.IsNullOrEmpty(searchQuery))
            {
                query = (IOrderedQueryable<BloodRequest>)query.Where(r => r.Location.Contains(searchQuery));
            }

            // Filter by Urgency
            if (!string.IsNullOrEmpty(urgency) && urgency != "All")
            {
                query = (IOrderedQueryable<BloodRequest>)query.Where(r => r.Urgency == urgency);
            }

            var requests = await query.ToListAsync();
            return View(requests);
        }

        // 2. صفحة إضافة طلب جديد (GET)
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // 3. معالجة إضافة طلب جديد (POST)
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BloodRequest request)
        {
            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                request.UserId = currentUser.Id;
                request.RequestDate = DateTime.Now;
                request.IsApproved = false; // All requests need admin approval first

                _context.BloodRequests.Add(request);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Your blood donation request has been submitted and is waiting for admin approval.";
                return RedirectToAction(nameof(Index));
            }
            // If model state is invalid, return to the create view to show errors
            return View(request);
        }

        // 4. عرض تفاصيل طلب معين
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var request = await _context.BloodRequests
                                        .Include(r => r.User)
                                        .FirstOrDefaultAsync(r => r.Id == id && r.IsApproved);

            if (request == null)
            {
                return NotFound(); // Or a custom "request not found or not approved" page
            }

            return View(request);
        }

        // --- Admin Actions ---

        // 5. لوحة تحكم الأدمن لمراجعة الطلبات المعلقة
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PendingApproval()
        {
            var pending = await _context.BloodRequests
                .Where(r => !r.IsApproved)
                .Include(r => r.User)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
            return View(pending);
        }

        // 6. أكشن الموافقة (للأدمن فقط)
        // أكشن الموافقة (للأدمن فقط)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _context.BloodRequests.FindAsync(id);
            if (request != null)
            {
                request.IsApproved = true;

                // ▼▼▼ الجزء الجديد: إنشاء إشعار للمستخدم صاحب الطلب ▼▼▼
                if (!string.IsNullOrEmpty(request.UserId))
                {
                    var notification = new Notification
                    {
                        Message = $"Your blood donation request for '{request.BloodType}' at '{request.Location}' has been approved.",
                        NotificationType = "Approved", // نوع الإشعار
                        UserId = request.UserId, // إرسال الإشعار لصاحب الطلب
                        LinkUrl = $"/BloodDonation/Details/{request.Id}" // رابط لتفاصيل الطلب
                    };
                    _context.Notifications.Add(notification);
                }
                // ▲▲▲ نهاية الجزء الجديد ▲▲▲

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(PendingApproval));
        }


        // 7. أكشن الرفض (للأدمن فقط)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var request = await _context.BloodRequests.FindAsync(id);
            if (request != null)
            {
                _context.BloodRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(PendingApproval));
        }
    }
}
