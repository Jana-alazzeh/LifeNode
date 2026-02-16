using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LifeNode.Models; // تأكدي من أن هذا هو الـ namespace الصحيح
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace LifeNode.Controllers
{
    [Authorize] // نجعل كل الأكشنز في هذا الكنترولر تتطلب تسجيل الدخول
    public class NotificationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Notification أو /Notification/Index
        public async Task<IActionResult> Index()
        {
            var currentUserId = _userManager.GetUserId(User);

            var notifications = await _context.Notifications
                                            .Where(n => n.UserId == currentUserId)
                                            .OrderByDescending(n => n.CreatedDate)
                                            .ToListAsync();

            return View(notifications);
        }

        // POST: /Notification/MarkAsRead/5
        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var currentUserId = _userManager.GetUserId(User);
            var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == currentUserId);

            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
                return Ok(); // إرجاع 200 OK للـ AJAX
            }

            return NotFound();
        }

        // POST: /Notification/MarkAllAsRead
        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var currentUserId = _userManager.GetUserId(User);
            var unreadNotifications = await _context.Notifications
                                                    .Where(n => n.UserId == currentUserId && !n.IsRead)
                                                    .ToListAsync();

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
