using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LifeNode.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace LifeNode.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly UserManager<ApplicationUser> _userManager;

        public EquipmentController(AppDbContext context, IWebHostEnvironment hostEnvironment, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
            _userManager = userManager;
        }

        // 1. عرض قائمة المعدات (المعتمدة فقط للجمهور)
        public async Task<IActionResult> Index()
        {
            var devices = await _context.MedicalDevices
                .Where(d => d.IsApproved) // عرض الأجهزة التي وافق عليها الأدمن فقط
                .Include(d => d.Owner)
                .ToListAsync();
            return View(devices);
        }

        // 2. صفحة إضافة جهاز جديد (GET)
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // 3. معالجة إضافة جهاز جديد (POST)
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MedicalDevice device, IFormFile imageFile)
        {
            // أضفنا هذا الشرط للتحقق من أن ملف الصورة ليس فارغًا
            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError("imageFile", "Please select an image for the equipment.");
            }

            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                device.OwnerId = currentUser.Id;
                device.PostedDate = DateTime.Now;
                device.IsApproved = false;

                // --- معالجة الصورة ---
                if (imageFile != null && imageFile.Length > 0)
                {
                    try
                    {
                        string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads");
                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(fileStream);
                        }
                        device.ImageUrl = uniqueFileName;




                    }
                    catch (Exception ex)
                    {
                        // إذا حدث خطأ أثناء رفع الصورة، أضفه إلى ModelState
                        ModelState.AddModelError(string.Empty, $"An error occurred while uploading the image: {ex.Message}");
                        return View(device);
                    }
                }

                // --- الحفظ في قاعدة البيانات ---
                try
                {
                    _context.MedicalDevices.Add(device);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Your equipment has been submitted and is pending admin approval.";
                    return RedirectToAction(nameof(Create));
                }
                catch (Exception ex)
                {
                    // إذا حدث خطأ أثناء الحفظ، أضفه إلى ModelState
                    ModelState.AddModelError(string.Empty, $"An error occurred while saving to the database: {ex.Message}");
                    return View(device);
                }
            }

            // إذا وصلنا إلى هنا، فهذا يعني أن ModelState غير صالح
            // سنعيد عرض الصفحة مع رسائل الخطأ
            return View(device);
        }


        // 4. لوحة تحكم الأدمن لمراجعة الطلبات المعلقة
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PendingApproval()
        {
            var pending = await _context.MedicalDevices
                .Where(d => !d.IsApproved) // جلب الأجهزة غير المعتمدة فقط
                .Include(d => d.Owner)
                .ToListAsync();
            return View(pending);
        }

        // 5. أكشن الموافقة (للأدمن فقط)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var device = await _context.MedicalDevices.FindAsync(id);
            if (device != null)
            {
                device.IsApproved = true; // تغيير الحالة لموافق عليه
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(PendingApproval));
        }

        // 6. عرض تفاصيل الجهاز
        public async Task<IActionResult> Details(int id)
        {
            var device = await _context.MedicalDevices
                .Include(d => d.Owner)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (device == null)
            {
                return NotFound();
            }

            return View(device);
        }




        // أكشن الرفض (للأدمن فقط)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var device = await _context.MedicalDevices.FindAsync(id);
            if (device != null)
            {
                // يمكنك هنا حذف الصورة المرتبطة بالجهاز إذا أردت
                // ... كود حذف الصورة ...

                _context.MedicalDevices.Remove(device); // حذف الطلب
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(PendingApproval));
        }

    }
}
